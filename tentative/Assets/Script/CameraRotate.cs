using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CameraRotate : MonoBehaviour
{
    [SerializeField] private GameObject player; //プレイヤーを格納
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        //左シフトが押されているとき
        if(Input.GetKey(KeyCode.LeftShift))
        {
            //プレイヤーを中心に-5度回転
            transform.RotateAround(player.transform.position, Vector3.up, -5f);
        }
        else if (Input.GetKey(KeyCode.RightShift))
        {
            //プレイヤーを中心に5度回転
            transform.RotateAround(player.transform.position, Vector3.up, 5f);
        }
    }
}
