using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Player : MonoBehaviour
{
    //プレイヤーが操作するクラス
    [Header("参照するTransform")]
    [SerializeField] Transform shootingPoint; //弾が出る場所
    [Header("参照するゲームオブジェクト")]
    [SerializeField] GameObject bullet; //弾丸のオブジェクト
    [SerializeField] GameObject cameraObject; //メインカメラ
    [Header("Playerの行動によってSEが出る場合ここに格納")]
    [SerializeField] AudioSource playerSfxSource; //プレイヤーが持っているAoudioSource
    [SerializeField] AudioClip[] playerSfxClip; //InspectorでSEを格納する
    //ChaaraMovementを使用するための土台
    private MoveBehaviourInterface moveBehaviour;
    //コンポーネント
    private Rigidbody rigidBody;
    private Animator animator; //キャラクターのアニメーション
    private AnimationHandler animationHandler; //アニメーションを管理するクラス。MonoBehaviourではないため、初期化演算子が可能
    private UIManager uiManager; //UIを管理するクラス。

    private AnimatorStateInfo animStateInfo;

    // Start is called before the first frame update
    void Start()
    {
        moveBehaviour = GetComponent<CharaMovement>();
        animator = GetComponent<Animator>();
        animationHandler = new AnimationHandler(animator);
        rigidBody = GetComponent<Rigidbody>();
        uiManager = GameObject.Find("Canvas_UIManagerObject").GetComponent<UIManager>();
        animStateInfo = animator.GetCurrentAnimatorStateInfo(0);
    }

    // Update is called once per frame
    void Update()
    {
        //ゲーム開始時のテキストを進めていくメソッドを呼び出すメソッド
        textLoadingOpelation();
        //銃を撃つ処理を持つメソッドを呼び出す
        GunMovement();
        if (animStateInfo.IsName("GunPouse")) Debug.Log("デバッグ１");
        if (animStateInfo.IsName("GunPouse.GunAction")) Debug.Log("デバッグ２");
    }
    private void FixedUpdate()
    {
        //キャラクターのX軸回転
        moveBehaviour.CharaPerspectiveRotation(this.gameObject, cameraObject);
    }
    private void GunMovement()
    {
        //左クリックを押した瞬間
        if(Input.GetMouseButtonDown(0))
        {
            //銃を撃つアニメーションと弾丸を飛ばす処理
            moveBehaviour.InputHandler(animationHandler, shootingPoint, bullet);
            //発砲音
            PlayerSE(0, 0.6f);
        }
    }
    //プレイヤーの操作によってテキストを進めていく
    private void textLoadingOpelation()
    {
        //テキストを進めていくメソッドを呼ぶ
        if(Input.GetMouseButtonDown(1)) uiManager.LoadingTextOperation();
    }
    //発砲したときに出るSE
    private void PlayerSE(int index, float sfxVolume)
    {
       playerSfxSource.volume = sfxVolume;
       playerSfxSource.PlayOneShot(playerSfxClip[index]);
    }
}
