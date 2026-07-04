using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AudioManager : MonoBehaviour
{
    //AudioListの番号
    //０＝TitleBGM
    //１＝ResultBGM
    [Header("BGM、環境音、オブジェクトからでるSE")]
    public static AudioManager instance;

    public AudioSource bgmSource;
    public AudioSource sfxSource;

    public AudioClip[] bgmClips;
    public AudioClip[] sfxClip;

    private GameManager gameManager;
    private int currentBGMaudioListIndex = 100;

    bool bgmFlag = false;
    // Start is called before the first frame update
    void Start()
    {
        if(instance == null)　instance = this;
        else　Destroy(gameObject);
        
        //シーン遷移しても破壊されない
        DontDestroyOnLoad(gameObject);
        //コンポーネントをゲームオブジェクトから取得
        gameManager = GameObject.Find("GameManager").GetComponent<GameManager>();
    }


    // Update is called once per frame
    public void PlayBGM(AudioList audioList, float volume, int num)
    {
        if(num ==  0)
        {
            //Update()でGBMをSTOPしてからPlayしたら再生されない（正確にはStopとPlayを繰り返す）
            //毎フレーム処理（Update()）で一度だけ実行するため
            if (currentBGMaudioListIndex == (int)audioList) return;
            bgmSource.clip = bgmClips[(int)audioList];
            bgmSource.Play();
            //再生されたBGMのインデックスを格納
            currentBGMaudioListIndex = (int)audioList;
        }
        if(num == 1)
        {
            bgmSource.UnPause();
        }
        bgmSource.volume = volume;
    }
    //BGMを止めるまたは一時中断する
    public void CeaseBGM(int num)
    {
        //Update()内で処理をしているため、Stopしてしまうと再生しても止まったままになる
        //そのため、BGＭを一旦止める処理をする
        //０＝BGMを止める：１＝中断する
        if (num == 0) bgmSource.Stop();
        if (num == 1) bgmSource.Pause();
    }
    public void PlaySFX(int index)
    {
        sfxSource.PlayOneShot(sfxClip[index]);
    }
}
