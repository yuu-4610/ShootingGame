using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerFollowCamera : MonoBehaviour
{
    [SerializeField] private Transform player; //注視対象プレイヤー

    [SerializeField] private float distance = 15.0f; //注視対象プレイヤーからカメラを離す
    [SerializeField] private Quaternion vRotation; //カメラの垂直回転
    [SerializeField] public Quaternion hRotation; //カメラの水平回転

    [SerializeField] private float turnSpeed = 10.0f;   // 回転速度
    // Start is called before the first frame update
    void Start()
    {
        //回転の初期化
        vRotation = Quaternion.Euler(30, 0, 0); //垂直回転
        //初期値で無回転にする
        hRotation = Quaternion.identity; // 水平回転
        transform.rotation = hRotation * vRotation;

        //位置の初期化
        //player位置から距離distanceだけ手前に引いた位置を設定する
        transform.position = player.position - transform.rotation * Vector3.forward * distance;

    }

    private void LateUpdate()
    {
        //水平線の更新
        if (Input.GetMouseButton(0)) hRotation *= Quaternion.Euler(0, Input.GetAxis("Mouse X") * turnSpeed, 0);

        //カメラの回転の更新
        //方法１：垂直回転してから水平回転する合成回転とする
        transform.rotation = hRotation * vRotation;
        Debug.Log(transform.rotation);

        //カメラの位置の更新
        //player位置から距離distanceだけ手前に引いた位置を設定する
        transform.position = player.position - transform.rotation * Vector3.forward * distance;
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
