using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SelectButton : MonoBehaviour
{
    //０：スタートボタン
    //１：戻るボタン
    //２：ヒットモード
    //３：スコアモード
    [SerializeField] GameObject[] selectButtonObject;
    [SerializeField] GameManager gameManager;
    private AudioManager audioManager;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    public void StartButton()
    {
        audioManager = GameObject.Find("AudioManager").GetComponent<AudioManager>();
        audioManager.PlaySFX(0);
        SceneManager.LoadSceneAsync("GameScene");
    }
    public void BackButton()
    {
        selectButtonObject[0].SetActive(true);
    }
    public void HitRateButton()
    {
        Debug.Log("ヒット");
        gameManager.GameModeType = ModeType.HitRateMode;
        SceneManager.LoadScene("GameScene");
    }
    public void ScoreButton()
    {
        Debug.Log("スコア");
        gameManager.GameModeType = ModeType.ScoreMode;
        SceneManager.LoadScene("GameScene");
    }
}
