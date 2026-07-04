using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerTest : MonoBehaviour
{
    [SerializeField] private Vector3 velocity; //移動方向
    [SerializeField] private float moveSpeed; //移動速度

    [SerializeField] private float applySpeed = 0.1f; // 回転の適用速度

    [SerializeField] private PlayerFollowCamera refCamera; // カメラの水平回転を参照する用
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        //WASD入力から、XZ平面（水平な地面）を移動する方向（velocity）を得る
        velocity = Vector3.zero;
        if (Input.GetKey(KeyCode.W)) velocity.z += 1;
        if (Input.GetKey(KeyCode.A)) velocity.x -= 1;
        if (Input.GetKey(KeyCode.S)) velocity.z -= 1;
        if (Input.GetKey(KeyCode.D)) velocity.x += 1;
        //normalizedで正規化
        //速度ベクトルの長さを1秒でmoveSpeedだけ進むよう調整する
        velocity = velocity.normalized * moveSpeed * Time.deltaTime;

        //いずれかの方向に移動している場合
        if(velocity.magnitude > 0)
        {
            //プレイヤーの回転の更新
            //無回転状況のプレイヤーのZ+方向（後頭部）を、移動方向（-velocity）に回す回転に段々と近づける
            transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(refCamera.hRotation * -velocity), applySpeed);

            //プレイヤーの位置の更新
            //移動方向ベクトルを足していく
            transform.position += refCamera.hRotation * velocity;
        }

    }
}
