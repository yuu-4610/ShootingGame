using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TimeScoreMode : MonoBehaviour, ModeManagerInterface
{
    private GameObject scorePrefab, noneScorePrefab; //Prefabを格納
    AudioManager audioManager;
    int addScoreTargetCount = 0;
    private float timeValue = 30; //時間制限
    private int targetMaxValue = 100; //ターゲットの数、一応の設定
    public float TimeValue { get { return timeValue; } }
    public float timeCount = 0; //タイムリミットを格納
    private int randomTargetKinds, randomNoneScoreTargetKinds; //
    Coroutine coroutine; //コルーチン
    bool isGenerateTrigger; //ターゲット生成時に判定(false=ターゲット生成：true=ターゲット生成不可)
    bool isTimeFlag = false; //カウントする判定(false=カウントできない：true=カウントできる)
    bool isCoroutineFlag = false; //コルーチンを開始する判定(false=コルーチン可：true=コルーチン不可)
    public bool isFinished { get; set; }
    public string str = "アップデート";
    public int scoreCount = 0;
    // Start is called before the first frame update
    void Start()
    {
        timeCount = timeValue;
        isFinished = false;
        audioManager = GameObject.Find("AudioManager").GetComponent<AudioManager>();
    }
    void Update() 
    {
        TimeCount();
    }
    void LateUpdate()
    {

    }

    // Update is called once per frame
    public void modeSettingFunction(GameObject[] gameObjects)
    {
        //コルーチンを一度だけ実行する
        //GameModeManagerのフラグ管理で一度しか呼ばれないようになっている
        scorePrefab = null;
        noneScorePrefab = null;
        //コルーチンを始める
        coroutine = StartCoroutine(TargetInitializeCount(gameObjects));
        isTimeFlag = true;
        isCoroutineFlag = true;
    }
    private Vector3 targetTransform()
    {
        //ターゲットが出る場所をランダムに決める
        float xPosition = Random.Range(9, 48);
        float yPosition = Random.Range(24, 43);
        float zPosition = -25;

        return new Vector3(xPosition, yPosition, zPosition);
    }

    //タイム制でスコアを競う
    private IEnumerator TargetInitializeCount(GameObject[] gameObjects)
    {
        //Debug.Log("ターゲットコルーチンスタート");
        for (int i = 0; i < targetMaxValue; ++i)
        {
            //ターゲットが破壊されたら呼び出す処理をする
            //加点と減点のターゲットを1つずつ出す
            //０、１、２は加点ターゲット
            //３，４，５は減点ターゲット

            addScoreTargetCount++;
            Debug.Log(addScoreTargetCount);
            isGenerateTrigger = false;
            bool isLoopFrag = true;

            if (scorePrefab == null || noneScorePrefab == null)
            {
                //Debug.Log("Prefab生成");
                //１，２回目は加算数・減点数の少ない手ターゲットを出す
                if (addScoreTargetCount % 3 != 0)
                {
                    //加点ターゲット
                    randomTargetKinds = 0;
                    //減点ターゲット
                    randomNoneScoreTargetKinds = 3;
                    audioManager.PlaySFX(1);

                    scorePrefab = Instantiate(gameObjects[randomTargetKinds], targetTransform(), Quaternion.Euler(0, -90, 90));
                    noneScorePrefab = Instantiate(gameObjects[randomNoneScoreTargetKinds], targetTransform(), Quaternion.Euler(0, -90, 90));
                    isGenerateTrigger = true;
                }
                //３回に一回加点数・減点数の多いターゲットを出す
                else
                {
                    //加点ターゲット
                    randomTargetKinds = 1;
                    //減点ターゲット
                    randomNoneScoreTargetKinds = 4;
                    audioManager.PlaySFX(1);

                    scorePrefab = Instantiate(gameObjects[randomTargetKinds], targetTransform(), Quaternion.Euler(0, -90, 90));
                    noneScorePrefab = Instantiate(gameObjects[randomNoneScoreTargetKinds], targetTransform(), Quaternion.Euler(0, -90, 90));
                    isGenerateTrigger = true;
                }
            }

            while (isLoopFrag)
            {                
                //どちらかが破壊されたら
                if (scorePrefab == null || noneScorePrefab == null)
                {
                    PrefabDestroy(scorePrefab, noneScorePrefab);
                    isGenerateTrigger = true;
                    isLoopFrag = false;
                    break;
                }
                //３秒間の間にターゲットが破壊されなかったら
                yield return null;
            }
            PrefabDestroy(scorePrefab, noneScorePrefab);
        }
    }
    private void TimeCount()
    {
        //Modeを開始するメソッドを呼んだら始める
        if (!isTimeFlag) return;
        //スコアが０以下になったら強制的に０にする
        if (scoreCount <= 0) scoreCount = 0;
        //タイムリミットは30秒、０秒になったらコルーチンを止める
        timeCount -= Time.deltaTime;
        if (timeCount < 0.0f)
        {
            PrefabDestroy(scorePrefab, noneScorePrefab);
            StopCoroutine(coroutine);
            timeCount = 0.0f;
            isFinished = true;
        }
    }
    //２つのPrefabオブジェクトを破壊する
    private void PrefabDestroy(GameObject pefabObject, GameObject pefabObject1)
    {
        Destroy(pefabObject);
        Destroy(pefabObject1);
    }
}
