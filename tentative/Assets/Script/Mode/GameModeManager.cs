using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Accessibility;

public enum ModeType
{
    HitRateMode,
    ScoreMode
}
public class GameModeManager : MonoBehaviour 
{
    public ModeType mode;
    public GameObject[] targetObject;
    private ModeManagerInterface hitRateModeBehaviour;
    private ModeManagerInterface ScoreModeBehaviour;
    [SerializeField] MonoBehaviour hitRateMode;

    void Start()
    {
        GameObject temp1 = new GameObject("Temp1");

        hitRateModeBehaviour = GetComponent<HitRateMode>();
        
    }
    public void SetUpModeType(ModeType m_ModeType)
    {
        mode = m_ModeType;
        switch (mode)
        {
            case ModeType.HitRateMode:
                Debug.Log("ñ‚ëËÇ»ìzÅF" + hitRateModeBehaviour);
                hitRateModeBehaviour.modeSettingFunction(targetObject);
                break;
            case ModeType.ScoreMode:
                break;
        }
    }
}
