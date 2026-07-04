using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class HitRateMode : MonoBehaviour, ModeManagerInterface
{  
    private GameObject prefab;
    AudioManager audioManager;
    private int targetCountLimit = 15; //ターゲットの数＝targetCountlimit-1
    public int TargetCountLimit { get { return targetCountLimit; } }
    private int targetLimitTime = 1; //ターゲットが破壊される秒数
    public float targetCount = 0; //破壊されたターゲットをカウントする
    private float targetDestroyTimeCount = 0; //破壊されるまでのカウント。カウント中に破壊すると新しいターゲットを生成する
    private bool isCoroutineFlag = false;
    public bool isFinished { get; set; } //コルーチンが終わったかどうか
    // Start is called before the first frame update
    void Start()
    {
        isFinished = false;
        audioManager = GameObject.Find("AudioManager").GetComponent<AudioManager>();
    }
    //GameManagerのStart()で呼び出したい
    public void modeSettingFunction(GameObject[] gameObjects)
    {
        //コルーチンを一度だけ実行
        StartCoroutine(targetGenetate(gameObjects));
    }
    Vector3 targetTransform()
    {
        //ターゲットが出る場所をランダムに決める
        float xPosition = Random.Range(9, 48);
        float yPosition = Random.Range(24, 43);
        float zPosition = -25;

        return new Vector3(xPosition, yPosition, zPosition);
    }
    IEnumerator targetGenetate(GameObject[] targetObjects)
    {
        //targetCountLimitの値分繰り返す
        for (int i = 0; i < targetCountLimit; i++)
        {
            Debug.Log("カウント：" + i);
            //GameModeManagerにアタッチしたオブジェクトを使う
            //出現する場所はx,y,zともに完全ランダム
            if (prefab == null)
            {
                //Debug.Log("こウント");
                prefab = Instantiate(targetObjects[0], targetTransform(), Quaternion.Euler(0, -90, 90));
                audioManager.PlaySFX(1);
            }
            //targetGenerateTimeCountの間に処理をする
            while (targetDestroyTimeCount < targetLimitTime)
            {
                //Debug.Log("タイムカウント中");
                targetDestroyTimeCount += Time.deltaTime;                
                //if (i > targetCountLimit + 1) 
                if (prefab == null)
                {
                    //Debug.Log("破壊された");
                    targetDestroyTimeCount = 0;
                    yield return null;
                    break;
                }
                yield return null;
            }
            if(prefab!=null)
            {
                //Debug.Log("ケウント");
                targetDestroyTimeCount = 0;
                Destroy(prefab);
                yield return null;
            }
        }
        //GameModeManagerで使用している
        isFinished = true;
    }
}
