using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SocialPlatforms.Impl;

public class targetObject : MonoBehaviour
{
    //コルーチン内で生成されるターゲットに持たせるクラス
    private HitRateMode hitRateMode;
    private TimeScoreMode scoreMode;
    private ModeType modeType;
    private GameManager gameManager;

    private void Start()
    {
        //コンポーネントをゲームオブジェクトから取得
        gameManager = GameObject.Find("GameManager").GetComponent<GameManager>();
        hitRateMode = GameObject.Find("ModeManager").GetComponent<HitRateMode>();
        scoreMode = GameObject.Find("ModeManager").GetComponent<TimeScoreMode>();

        modeType = gameManager.GameModeType;
    }

    // Start is called before the first frame update
    private void OnCollisionEnter(Collision collision)
    {
        if(collision.gameObject.tag == "bullet")
        {
            //弾丸がターゲットにあたったら破壊、HitRateModeのtargetCountにカウント
            if (modeType == ModeType.HitRateMode)
            {
                hitRateMode.targetCount++;
            }
            if(modeType == ModeType.ScoreMode)
            {
                //ターゲットごとにタグを設定し判別する
                //加点
                if (this.gameObject.tag == "targetOneScore_1") scoreMode.scoreCount++;
                else if(this.gameObject.tag == "targetOneScore_2") scoreMode.scoreCount += 2;
                //減点
                else if(this.gameObject.tag == "targetDeductionScore_1") scoreMode.scoreCount--;
                else if(this.gameObject.tag == "targetDeductionScore_2") scoreMode.scoreCount -= 2;
            }
        }
        Destroy(this.gameObject);
    }
}
