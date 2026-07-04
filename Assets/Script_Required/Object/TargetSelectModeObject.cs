using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TargetSelectModeObject : MonoBehaviour
{
    //public ModeType modeType;
    private GameManager gameManager;
    // Start is called before the first frame update
    void Start()
    {
        gameManager = GameObject.Find("GameManager").GetComponent<GameManager>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    private void OnCollisionEnter(Collision collision)
    {
        if(collision.gameObject.tag == "bullet")
        {
            //タグがselectTargetであればゲームのモードをセット
            if(this.gameObject.tag == "HitModeTarget") gameManager.GameModeType = ModeType.HitRateMode;
            else if(this.gameObject.tag == "ScoreModeTarget") gameManager.GameModeType = ModeType.ScoreMode;
            Destroy(this.gameObject);
        }
    }
}
