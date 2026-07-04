using System.Collections;
using System.Collections.Generic;
using UnityEditor;

using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
    //このクラスはSceneを跨いで存在するため、アタッチする変数を作るとエラーや例外が起こりやすいため作らない。

    //各マネージャーを使用するための変数
    //[SerializeField] GameModeManager modeManager;
    GameManager instance; //GameManagerのシングルトン
    private GameModeManager gameModeManager; //GameModeManagerを取得
    private AudioManager audioManager; //AudioManagerを取得
    private UIManager uiManager;

    //↓は要相談
    private ModeType gameMode; //ゲームのモードを格納する
    public ModeType GameModeType { set {  gameMode = value; } get { return gameMode; } }

    private AudioList audioList;

    private string currentSceneName; //アクティブのシーンの名前を取得
    private float bgmVolume; //BGMの音量
    Scene currentScene;
    
    // Start is called before the first frame update
    void Awake()
    {
        //SceneLoadObject(ModeType.HitRateMode);
        if(instance == null) instance = this;
        else Destroy(gameObject);

        //シーンをまたいでも破壊されない
        DontDestroyOnLoad(this.gameObject);

        //AudioManagerオブジェクトからコンポーネントを取得
        audioManager = GameObject.Find("AudioManager").GetComponent<AudioManager>();

        //音量の設定
        bgmVolume = 0.8f;
    }

    // Update is called once per frame
    void Update()
    {
        //現在のScene名を取得
        currentScene = SceneManager.GetActiveScene();
        SceneManager.activeSceneChanged += OnActiveSceneChanged;

        //マウスの表示を管理する
        mouseCursorActivity();

        //ゲームを終了する
        if (Input.GetKeyDown(KeyCode.Escape)) Application.Quit();

        //シーン切り替えをswitch文で管理
        switch (currentScene.name)
        {
            //タイトルシーンに遷移したときに実行
            case "TitleScene":
                //AudioManagerのbgmSourceが再生中でなければ
                audioManager.PlayBGM(AudioList.TitleBGM, bgmVolume, 0);
                break;
            //ゲームシーンに遷移したときに実行
            case "GameScene":
                //コンポーネントはできている
                gameModeManager = GameObject.Find("ModeManager").GetComponent<GameModeManager>();
                uiManager = GameObject.Find("Canvas_UIManagerObject").GetComponent<UIManager>();

                //----------ここからゲーム本編の処理が始まる----------------------------------
                //シーン最初にモード選択用ターゲットを生成
                gameModeManager.ModeSelectTargetGenerate();
                //テキストをフラッシュ変換
                uiManager.MouseIlustFlash();

                //スタート用のターゲットを出すだけ
                //モード選択用ターゲットが破壊されたら実行
                gameModeManager.StartTargetGenerate(gameMode);

                //スタート用ターゲットが破壊されたら実行される
                gameModeManager.MainStart(gameMode);

                //ゲーム終了後にリザルトへ移行する
                if(gameModeManager.isStartGame) gameModeManager.Finished();
                break;
            default:
                break;
        }
    }
    //Sceneの開始時に一番最初に流すBGM
    void OnActiveSceneChanged(Scene prevScene, Scene nextScene)
    {
        if (nextScene.name == "TitleScene")
        {
            audioManager.PlayBGM(AudioList.TitleBGM, bgmVolume, 0);
        }
        if(nextScene.name == "GameScene")
        {
            audioManager.PlayBGM(AudioList.ResultBGM, bgmVolume, 0);
        }
    }
    private void mouseCursorActivity()
    {
        //マウスの表示を管理
        if (SceneManager.GetActiveScene().name == "TitleScene") Cursor.visible = true;
        if (SceneManager.GetActiveScene().name == "GameScene") Cursor.visible = false;
    }
}
