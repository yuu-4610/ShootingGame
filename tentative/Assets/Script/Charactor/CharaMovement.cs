using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CharaMovement : MonoBehaviour, MoveBehaviourInterface
{
    private Quaternion hRotation;
    float hMouseRotation = 0;

    [SerializeField] float timeBetweenShooting; //発射レート
    [SerializeField] float reloadTime; //リロード時間
    [SerializeField] int magazineSize;
    private float spread;
    private float shootForce = 100.0f; //発射の威力
    public Quaternion horizontalRotation { get { return hRotation; } }

    int bulletsShot;
    bool shootingm, readyToShoot;
    void Start()
    {
        
    }

    public void CharaPerspectiveRotation(GameObject gameObject)
    {
        Debug.Log("成功");
        //マウスの入力情報
        float hAxis = Input.GetAxis("Mouse X");
        //垂直回転角は累積義値で保持の更新
        hMouseRotation += hAxis * 5.0f;
        hMouseRotation = Mathf.Clamp(hMouseRotation, -40, 40);
        //毎フレーム値を代入（更新）
        //アニメーションで変化した分角度を増分する
        hRotation = Quaternion.Euler(0, hMouseRotation + 50f, 0);
        //プレイヤーの回転を更新
        gameObject.transform.rotation = Quaternion.Slerp(gameObject.transform.rotation, hRotation, 0.5f);
    }

    public void GunPouse(AnimationHandler animationHandler, bool isGun)
    {
        //銃を構えるアニメーションを持つメソッドを呼び出す
        GunPouseAnimation(animationHandler, isGun);
    }

    //--------------------------------------------------------------
    //アニメーションを呼び出すメソッド
    private void GunPouseAnimation(AnimationHandler animationHandler, bool isGun)
    {
        animationHandler.GunPouse(isGun);
    }
    private void GunMoveAnimation(AnimationHandler animationHandler)
    {
        animationHandler.GunMovement();
    }
    //--------------------------------------------------------------
    //銃を撃つ処理
    public void InputHandler(AnimationHandler animationHandler, Transform shootingPoint, GameObject bullet, GameObject cameraObject)
    {
        //銃を撃つアニメーションを持つメソッドを呼び出す
        GunMoveAnimation(animationHandler);

        //画面の中央にRayを飛ばす
        Ray ray = cameraObject.GetComponent<Camera>().ViewportPointToRay(new Vector3(0.5f, 0.5f, 0.5f));
        RaycastHit rayHit;

        Vector3 targetPoint;
        if(Physics.Raycast(ray, out rayHit, 1000f))
        {
            targetPoint = rayHit.point;
        }
        else
        {
            targetPoint = ray.GetPoint(10);
        }
        //銃口から見たターゲットの方向を取得
        Vector3 directionWithoutSpread = targetPoint - shootingPoint.position;
        //Vector3 directionWithSpread = directionWithoutSpread + new Vector3(spread, 0, 0);
        Vector3 directionWithSpread = directionWithoutSpread;
        //弾を生成
        GameObject currentBullet = Instantiate(bullet, shootingPoint.position, Quaternion.identity);
        //弾を前方に向かせる
        currentBullet.transform.forward = directionWithSpread.normalized;
        //弾に力を加える
        currentBullet.GetComponent<Rigidbody>().AddForce(directionWithSpread.normalized * shootForce, ForceMode.Impulse);
        //Destroy(bullet, 1f);
    }
}
