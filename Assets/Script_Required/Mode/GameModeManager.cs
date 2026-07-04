using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Accessibility;
using UnityEngine.SceneManagement;
using UniVRM10;

public class GameModeManager : MonoBehaviour 
{
    //各マネージャーを使用するための変数
    private GameManager gameManager; //GameManager使用用
    private GameModeManager instance; //シングルトン用変数
    private AudioManager audioManager;
    private UIManager uiManager; //UIManagerを格納する

    //ゲームモード用変数
    private ModeManagerInterface hitRateModeBehaviour; //ヒットモードのインスタンスを格納する変数
    private ModeManagerInterface ScoreModeBehaviour; //スコアモードのインスタンスを格納する変数
    private ModeManagerInterface SetModeBehaviour;　//選択されたモードを格納

    //↓は要相談
    public ModeType mode; //取得したモードを格納する
    public GameObject[] targetObjects; //生成するターゲットオブジェクト
    

    //StartTargetGenerate()セット
    private bool isStartTargetGenerateMethodFlag = false;
    private bool isStartTargetGenerateFlag = true; //スタート用ターゲットを生成できるかをフラグで管理
    public bool IsStartTargetGenerateFlag { get {  return isStartTargetGenerateFlag; } }
    //ModeSelectTargetGenerate()セット
    private bool isModeSelectGenerateFlag = false; //フラグ管理で一度だけ実行
    private bool isModeSelectMethodFlag = true; //メソッドの実行フラグ
    //MainStart()セット
    public bool isStartGame = false;
    private bool isMainMeshodFlag = false;
    //ターゲットオブジェクト
    private GameObject targetStartObjectPrefab; //スタート用ターゲットを格納
    private GameObject targetSelectHitModeObjectPrefab; //ヒットモード選択用ターゲットを格納
    private GameObject targetSelectScoreModeObjectPrefab; //スコアモード選択用ターゲットを格納

    private float startCount; //スタートオブジェクトが破壊されてからカウント
    private int startTime = 4; //ゲームが始まるまでの時間
    private float bgmVolume = 0.8f;
    private Vector3 selectHitModePrefabPosition, selectScoreModePrefabPosition;
    private Quaternion selectPrefabQuaternionEuler;

    void Start()
    {
        if (instance == null) instance = this;
        else Destroy(gameObject);
        startCount = 0f;
        //選択用ターゲットのポジションと回転率を設定
        selectHitModePrefabPosition = new Vector3 (21, 27, -25);
        selectScoreModePrefabPosition = new Vector3(35, 27, -25);
        selectPrefabQuaternionEuler = Quaternion.Euler(0, 270, 90);
        //ゲームオブジェクトからコンポーネントを取得
        uiManager = GameObject.Find("Canvas_UIManagerObject").GetComponent<UIManager>();
        gameManager = GameObject.Find("GameManager").GetComponent<GameManager>();
        audioManager = GameObject.Find("AudioManager").GetComponent<AudioManager>();
    }
    private void Update()
    {
        
    }

    //選択したターゲットによって処理を変えるメソッド
    private void SetUpModeType(ModeType m_ModeType)
    {
        switch (m_ModeType)
        {
            //15*nあるターゲットをいくつ当てられるか
            //ターゲットが破壊されなかった場合、２秒後に破壊される
            case ModeType.HitRateMode:
                //コンポーネントの取得
                hitRateModeBehaviour = GetComponent<HitRateMode>();
                //ゲーム本編が始まるコルーチンを持つ
                //該当箇所でフラグ管理しているため一度だけ行われる
                hitRateModeBehaviour.modeSettingFunction(targetObjects);

                //クラスの情報を取得
                SetModeBehaviour = hitRateModeBehaviour;
                break;

            //時間制限の中でターゲットをいくつ撃ちぬけるか
            case ModeType.ScoreMode:
                //コンポーネントの取得
                ScoreModeBehaviour = GetComponent<TimeScoreMode>();
                //ゲーム本編が始まるコルーチンを持つ
                //該当箇所でフラグ管理しているため一度だけ行われる
                ScoreModeBehaviour.modeSettingFunction(targetObjects);

                //クラスの情報を取得
                SetModeBehaviour = ScoreModeBehaviour;
                break;
        }
    }

    //モード選択用ターゲットの生成
    //Updateで呼んでいるため、Flagで実行の可否を管理
    public void ModeSelectTargetGenerate()
    {
        if (!isModeSelectMethodFlag) return;
        //モード選択用ターゲットを一度だけ生成
        if (!isModeSelectGenerateFlag)
        {
            //ヒットモード用ターゲットを一度だけ生成
            targetSelectHitModeObjectPrefab = Instantiate(targetObjects[7], selectHitModePrefabPosition, selectPrefabQuaternionEuler);
            //スコアモード用ターゲットを一度だけ
            targetSelectScoreModeObjectPrefab = Instantiate(targetObjects[8], selectScoreModePrefabPosition, selectPrefabQuaternionEuler);
            isModeSelectGenerateFlag = true;
        }
        if(targetSelectScoreModeObjectPrefab == null || targetSelectHitModeObjectPrefab == null)
        {
            Destroy(targetSelectHitModeObjectPrefab);
            Destroy(targetSelectScoreModeObjectPrefab);
            //この処理を一度だけ実行、このメソッドを終了させる
            isModeSelectMethodFlag = false;
            //次の処理を実行、スタート用ターゲットを生成可能にする
            isStartTargetGenerateMethodFlag = true;
        }
    }
    //GameSceneに遷移直後に処理をする
    //ゲーム開始用ターゲットを生成するだけのメソッド。実行回数は１回のみ
    //Updateで呼んでいるため、Flagで実行の可否を管理
    public void StartTargetGenerate(ModeType modeType)
    {
        if (!isStartTargetGenerateMethodFlag) return;
        Debug.Log("実行回数");
        //一度だけ実行する
        if (isStartTargetGenerateFlag)
        {
            //スタート用ターゲットを一度だけ生成
            targetStartObjectPrefab = Instantiate(targetObjects[6], new Vector3(28, 27, -25), Quaternion.Euler(0, 90, 270));
            //ゲームテキスト内容の初期化
            uiManager.GameSceneTextInitialize(modeType);
            //専用テキストを固定する
            uiManager.IsTextLoading = false;
            uiManager.explanationUIText.text = "真ん中の的を当てたらスタート！";
            //生成処理を止める
            isStartTargetGenerateFlag = false;
        }
        //スタートターゲットが破壊されたら
        if (targetStartObjectPrefab == null && isStartTargetGenerateMethodFlag)
        {
            //次の処理を開始
            isMainMeshodFlag = true;
            //falseにしたらシューティング中にテキストが変動しない
            isStartTargetGenerateMethodFlag = false;
            Debug.Log("実行順１OK");
        }
    }
    //毎フレーム処理される
    //一度だけ実行される
    public void MainStart(ModeType modeType)
    {
        //trueで実行
        if (!isMainMeshodFlag) return;
        Debug.Log("実行１OK" + isMainMeshodFlag);
        //タイムカウントする
        startCount += Time.deltaTime;
        //説明用UIを非アクティブに
        uiManager.ExplanationUI.SetActive(false);
        //BGMの音量を段々と下げていき、一定値を超えたら中断する
        audioManager.bgmSource.volume *= 0.98f;
        if(audioManager.bgmSource.volume < 0.01 )
        {
            audioManager.bgmSource.volume = 0f;
            audioManager.CeaseBGM(1);
        }
        uiManager.StartCountText(startCount);
        //３秒後に一度だけ実行、このメソッドを終了
        //ここでreturnするとすぐにメソッドがダメになるためやらない
        if (startCount > startTime)
        {
            //モードによって表示するテキストを変える
            uiManager.modeText(modeType);
            Debug.Log("isStartTargetGenerateMethodFlag：true=毎フレーム・false=一度だけ" + isStartTargetGenerateMethodFlag);
            //実行はUpdae()であるが下のif文で一度だけしか処理されない
            if (!isStartGame)
            {
                //falseになっているが、一度だけしかされていない
                //isMainMeshodFlag = false;
                Debug.Log("isMainMeshodFlag" + isMainMeshodFlag);
                SetUpModeType(modeType);
                isStartGame = true;
            }
        }
    }
    //ゲーム本編終了後に処理
    public void Finished()
    {
        //各モードのコルーチンが終わった後に処理を実行
        if (!SetModeBehaviour.isFinished) return;
        Debug.Log("音量：" + audioManager.bgmSource.volume);
        
        //リザルト用のBGMを流す
        audioManager.PlayBGM(AudioList.ResultBGM, bgmVolume, 1);
        //画面遷移を促すテキストとボタンを用意する
        uiManager.ExplanationUI.SetActive(true);
        uiManager.explanationUIText.text = "もう一度遊ぶ：Aボタン\nタイトルへ戻る：Bボタン";
        if(Input.GetKeyDown(KeyCode.A)) SceneManager.LoadScene("GameScene");
        else if(Input.GetKeyDown(KeyCode.B)) SceneManager.LoadScene("TitleScene");
    }
}
