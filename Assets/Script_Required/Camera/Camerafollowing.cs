using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Animations;
using UnityEngine.Rendering.UI;
using static UnityEngine.GraphicsBuffer;

//同じゲームオブジェクトにカメラがないとエラーになる
[RequireComponent(typeof(Camera))]
public class Camerafollowing : MonoBehaviour
{
    //キャラクター用
    [SerializeField] GameObject targetCharactor;
    [SerializeField] GameObject targetCamera; //カメラの位置
    [SerializeField] private float CharaDistance;
    [SerializeField] private float StageDistance;
    [SerializeField] Camera uiCamera;
    private Quaternion vRotation; //水平方向の回転角度
    public Quaternion verticalRotation { get { return vRotation; } }
    private Quaternion hRotation; //垂直方向の回転角度
    public Quaternion horizontalRotation { get { return hRotation; } }

    //キャラクターの注視している中心点からのY座標の距離
    [SerializeField] float cameraYDistancePosition;
    [Header("Avatorの背骨とカメラの回転角度を連動")]
    [SerializeField] float smoothing;
    [SerializeField] Transform spineBoneTransform; //背骨のポーン（SpineやChest）

    //回転角度の制限値
    float maxLimit = 35f;
    float minLimit = -25f;
    float vMouseRotation = 0.0f; //回転角度の累積用変数


    // Start is called before the first frame update
    void Start()
    {
        CharaFollowingInitialize();

        //マウスを非表示にする
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void LateUpdate()
    {
        if (targetCharactor != null)
        {
            CharaCameraFollowing();
            //StageCameraFollowing();
        }
    }
    void CharaFollowingInitialize()
    {
        //回転の初期化
        vRotation = Quaternion.Euler(0, 0, 0); //垂直回転
        //初期化で水平方向の回転を初期化する
        transform.rotation = vRotation;

        //位置の初期化
        //player位置から距離dinstansceだけ手前に引いた位置を設定する
        //transform.position = (targetCharactor.transform.position + new Vector3(0, cameraYDistancePosition, 0)) - transform.rotation * Vector3.forward * CharaDistance;
        transform.position = targetCamera.transform.position + new Vector3(0, 0.3f, 0.6f);
    }

    public void CharaCameraFollowing()
    {
        //マウス操作の入力情報
        float vAxis = Input.GetAxis("Mouse Y");

        //垂直回転角は累積値で保持の更新
        vMouseRotation -= vAxis * 5.0f;
        //回転角度に制限をつける
        vMouseRotation = Mathf.Clamp(vMouseRotation, minLimit, maxLimit);

        //毎フレーム初期化する
        vRotation = Quaternion.Euler(vMouseRotation, 0, 0);

        //上半身の反りを計算
        //オイラー角に変換
        Quaternion targetRot = Quaternion.Euler(vMouseRotation * 0.5f, 0, vMouseRotation * 0.5f);
        //背骨の回転にカメラの回転角度を適応する
        spineBoneTransform.localRotation = Quaternion.Slerp(spineBoneTransform.localRotation, targetRot, smoothing);

        //カメラの位置の更新
        //背骨のX回転、キャラクターのY回転、背骨のZ回転
        Quaternion cameraRotation = Quaternion.Euler(spineBoneTransform.eulerAngles.x, targetCharactor.transform.eulerAngles.y, spineBoneTransform.eulerAngles.x);
        //キャラクターのY回転が傾いた分追加する
        transform.localRotation = cameraRotation * Quaternion.Euler(0, -50f, 0);
        transform.position = targetCamera.transform.position + new Vector3(0, 0.25f, 0.2f);

        //UI用カメラをMainCameraの位置に合わせる
        uiCamera.transform.localRotation = this.gameObject.transform.localRotation;
        uiCamera.transform.position = this.gameObject.transform.position;
    }
   
}

