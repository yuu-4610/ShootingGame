using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Player : MonoBehaviour
{
    [SerializeField] Transform shootingPoint; //弾が出る場所
    [SerializeField] GameObject bullet; //弾丸のオブジェクト
    [SerializeField] GameObject cameraObject;
    private MoveBehaviourInterface moveBehaviour;
    private Rigidbody rigidBody;
    private Animator animator;
    private AnimationHandler animationHandler;
    // Start is called before the first frame update
    void Start()
    {
        GameObject temp = new GameObject("Temp");
        moveBehaviour = temp.AddComponent<CharaMovement>();
        //moveBehaviour= new CharaMovement();
        Debug.Log("ここっここｋ：" +  moveBehaviour);
        animator = GetComponent<Animator>();
        animationHandler = new AnimationHandler(animator);
        rigidBody = GetComponent<Rigidbody>();
        Debug.Log(shootingPoint);
        Debug.Log(bullet);
    }

    // Update is called once per frame
    void Update()
    {
        //銃を撃つ処理を持つメソッドを呼び出す
        GunMovement();
    }
    private void LateUpdate()
    {
        //キャラクターのX軸回転
        moveBehaviour.CharaPerspectiveRotation(this.gameObject);
    }
    private void GunMovement()
    {
        if(Input.GetMouseButtonDown(0))
        {
            moveBehaviour.InputHandler(animationHandler, shootingPoint, bullet, cameraObject);
        }
    }
}
