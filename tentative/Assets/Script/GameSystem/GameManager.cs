using System.Collections;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    [SerializeField] GameModeManager modeManager;
    ModeType currentMode;
    // Start is called before the first frame update
    void Start()
    {
        //遊ぶModeを選択する（仮置き
        currentMode = ModeType.HitRateMode;
        Debug.Log("えおえおえおえおえ：" +  currentMode);
        modeManager.SetUpModeType(currentMode);
    }

    // Update is called once per frame
    void Update()
    {

    }
}
