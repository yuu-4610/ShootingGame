using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class UIManager : MonoBehaviour
{
    //ゲーム全体のテキストオブジェクトを管理するクラス

    //TODOが終わってから変数名を変更する
    public Text timeLimitText;
    public Text scoreText; //GameSceneの画面上中央に配置されているテキスト
    public Text explanationUIText; //ゲーム説明文用テキスト。explanationUIの子オブジェクト
    public Text startCountText; //スタートターゲットが破壊されてから３秒数えるテキスト
    [SerializeField] GameObject scoreSpliteObject; //「Score」と書かれているSplite
    [SerializeField] GameObject timeSpliteObject; //「Time」と書かれているSplite
    [SerializeField] GameObject ScoreBord; //ScoreMode用の得点早見表
    [SerializeField] GameObject explanationUI; //GameSceneの一番最初に説明を出す
    public GameObject ExplanationUI { get { return explanationUI; } } //explanationUIのgetter
    [SerializeField] Sprite[] explanationUIMouseIlust; //マウス画像
    [SerializeField] Image mouseIlust; //テキストの進行を促すマウスイラスト
    public Image MouseIlust { get { return mouseIlust; } }

    //コンポーネントするクラス
    [SerializeField] GameObject scoreTextObject; //スコア用テキストにアタッチされているクラスを利用するための変数
    private UIManager instance;
    private GameModeManager gameModeManager;
    private HitRateMode hitRateMode; //ヒットモード用スクリプトを格納
    private TimeScoreMode scoreMode; //スコアモード用スクリプトを格納

    //Resourceファイルからテキストを読み込むための変数
    private string[] textMessage;

    private int rowLength; //テキスト内の行数を取得する変数
    private int columnLength; //テキスト内の列数を取得する変数

    //カウントする変数
    private int textCount; //テキストの行をカウント
    private int scoreTotal;
    private float mouseIlustCount; //マウス画像をフラッシュ変換するためのカウント変数
    private bool isStartCount = false;
    private bool isTextLoading = true;
    public bool IsTextLoading { set { isTextLoading = value; } }
    private string explanationTextFile = "Text/ExplanationText";
    public string ExplanationTextFile { get { return explanationTextFile; } }
    private string anotherModeTextFile = "Text/AnotherModeText";
    public string AnotherModeTextFile { get { return anotherModeTextFile; } }

    // Start is called before the first frame update
    void Start()
    {
        if (instance == null) instance = this;
        else Destroy(gameObject);

        //GameManagerにアタッチされている３つのクラスをコンポーネントする
        gameModeManager = GameObject.Find("ModeManager").GetComponent<GameModeManager>();
        hitRateMode = GameObject.Find("ModeManager").GetComponent<HitRateMode>();
        scoreMode = GameObject.Find("ModeManager").GetComponent<TimeScoreMode>();
        //スコアをカウントする用のテキストからクラスをコンポーネントする

        //リザルト用のボードを非アクティブに
        scoreSpliteObject.SetActive(false);
        timeSpliteObject.SetActive(false);
        ScoreBord.SetActive(false);

        //スタートターゲットを破壊してから３秒数えるテキストを非表示に
        startCountText.enabled = false;

        timeLimitText.enabled = false;
        scoreText.enabled = false;

        //テキストの行をカウント
        textCount = 0;
        //マウス画像をフラッシュ変換するためのカウント変数
        mouseIlustCount = 0;

        //説明用UIをアクティブにする
        explanationUI.SetActive(true);
        LoadExplanationText(explanationTextFile);
        //行を一番最初にする
        explanationUIText.text = textMessage[0];
    }

    // Update is called once per frame
    void Update()
    {
        MouseIlustFlash();
    }
    //テキストの初期化
    //スタートオブジェクトが生成されたときに実行
    public void GameSceneTextInitialize(ModeType modeType)
    {
        if (ModeType.ScoreMode == modeType)
        {
            //使用するテキストオブジェクトのみアクティブに
            scoreText.enabled = true;
            timeLimitText.enabled = true;
            //タイムカウントするテキスト、スコア加算をするテキストをアクティブに
            timeSpliteObject.SetActive(true);
            scoreSpliteObject.SetActive(true);
            ScoreBord.SetActive(true);

            //ScoreModeの文字列
            //タイムカウントする
            timeLimitText.text = Mathf.Round(Mathf.Ceil(scoreMode.TimeValue)).ToString();
            //当たったターゲットをカウントしてく
            scoreText.text = scoreMode.scoreCount.ToString();
        }
        //ターゲットを加算していく
        else if (ModeType.HitRateMode == modeType)
        {
            //使用するテキストオブジェクトのみアクティブに
            scoreText.enabled = true;
            //タイムカウントするテキストを非アクティブに、スコア加算をするテキストをアクティブに
            timeSpliteObject.SetActive(false);
            scoreSpliteObject.SetActive(true);

            //HitRateModeの文字列
            //当たった数/規定数をカウントしていく
            scoreText.text = "0" + "/" + (hitRateMode.TargetCountLimit).ToString();
        }
    }
    //ModeTypeの情報がほしいためGameModeManagerで実装
    //シューティング中にテキストが変動するメソッド
    public void modeText(ModeType modeType)
    {
        Debug.Log("実行されている２");
        //scoreMode.timeCount秒から減らしていく
        if (ModeType.ScoreMode == modeType)
        {
            //ScoreModeの文字列
            //時間制限
            timeLimitText.text = Mathf.Round(scoreMode.timeCount).ToString();
            //スコアを加算していく
            scoreText.text = scoreMode.scoreCount.ToString();
        }
        //ターゲットカウントを加算していく
        else if (ModeType.HitRateMode == modeType)
        {
            //HitRateModeの文字列
            scoreText.text = hitRateMode.targetCount.ToString() + "/" + (hitRateMode.TargetCountLimit).ToString();
        }
    }

    //GameScene開始時に一度だけ読み込むメソッド
    public void LoadExplanationText(string fileName)
    {
        //テキストファイルのデータを取得するインスタンスを作成
        TextAsset textAsset = new TextAsset();
        //Resourcesフォルダから対象テキストを取得
        textAsset = Resources.Load(fileName, typeof(TextAsset)) as TextAsset;
        //テキスト全体をstring型で入れる変数を用意して入れる
        string textLines = textAsset.text;

        //Splitで一行ずつを代入した１次元配列を作成
        textMessage = textLines.Split('\n');

        //行数と列数を取得
        //タブ区切りを使うケース。CSVはカンマ区切り
        //列数を代入（横）：成功
        rowLength = textMessage.Length;
    }
    //一定時間でExplanatioTExtの内容を変更していくメソッド
    //Playerクラスで実装
    public void LoadingTextOperation()
    {
        if (!isTextLoading) return;
        //テキストの行をカウントし、進めていく
        textCount++;
        explanationUIText.text = textMessage[textCount].Replace("[kaigyo]", "\n");

        //最終行までいったら初めから
        if (textCount >= rowLength - 1)
        {
            textCount = 0;
            explanationUIText.text = textMessage[textCount];
        } 
    }
    //CharaMovementで実装、モード別に説明文を変更する
    public string AnotherModeText(ModeType modeType, string fileName)
    {
        LoadExplanationText(fileName);
        if (modeType == ModeType.ScoreMode) return textMessage[0].Replace("[kaigyo]", "\n");
        else if (modeType == ModeType.HitRateMode) return textMessage[1].Replace("[kaigyo]", "\n");
        else
        {
            Debug.Log(textMessage[2]);
            return textMessage[2].Replace("[kaigyo]", "\n");
        }
    }
    public void MouseIlustFlash()
    {
        //マウス画像をフラッシュで変えるために秒数をカウント
        mouseIlustCount += Time.deltaTime;
        //奇数なら
        if (Mathf.Round(mouseIlustCount) % 2 != 1) mouseIlust.sprite = explanationUIMouseIlust[0];
        //偶数なら
        if (Mathf.Round(mouseIlustCount) % 2 == 1) mouseIlust.sprite = explanationUIMouseIlust[1];
    }
    public void StartCountText(float timeCount)
    {
        if (isStartCount) return;
        ScoreBord.SetActive(false);
        //破壊した１秒後、カウントダウンが始まるように見せる
        if (timeCount > 1)
        {
            startCountText.enabled = true;
            //float値の小数点第１位以下を表示しないかつfloat値の切り上げ（例：1.25=2.0）
            startCountText.text = Mathf.Round(Mathf.Ceil(4f - timeCount)).ToString();
        }
        //タイムカウントが３を過ぎたら非表示に
        if (timeCount > 4f)
        {
            startCountText.enabled = false;
            isStartCount = true;
        }
    }
}
