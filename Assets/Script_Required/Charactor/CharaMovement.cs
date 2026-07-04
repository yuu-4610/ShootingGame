using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CharaMovement : MonoBehaviour, MoveBehaviourInterface
{
    private Quaternion hRotation;
    float hMouseRotation = 0;
    UIManager uiManager;

    //[SerializeField] float timeBetweenShooting; //発射レート
    //[SerializeField] float reloadTime; //リロード時間
    //[SerializeField] int magazineSize;
    private float shootForce = 200.0f; //発射の威力
    public Quaternion horizontalRotation { get { return hRotation; } }

    Ray ray;
    RaycastHit rayHit;

    void Start()
    {
        uiManager = GameObject.Find("Canvas_UIManagerObject").GetComponent<UIManager>();
    }

    public void CharaPerspectiveRotation(GameObject gameObject, GameObject cameraObject)
    {
        //画面の中央にRayを飛ばす。0.5＝画面中央
        ray = cameraObject.GetComponent<Camera>().ViewportPointToRay(new Vector3(0.5f, 0.5f, 0.5f));

        if (ray.direction == Vector3.zero) Debug.Log("零");

        if (Physics.Raycast(ray, out RaycastHit hit, 100f))
        {
            UIActivity(false, false);
            // 特定のタグや名前などでオブジェクトを判定しテキストを変更する
            //レティクルがターゲットに当たっていればページ進行を促すマウスのイラストを非アクティブに
            if (hit.collider.CompareTag ("HitModeTarget"))
            {
                uiManager.explanationUIText.text = uiManager.AnotherModeText(ModeType.HitRateMode, uiManager.AnotherModeTextFile);
            }
            else if(hit.collider.CompareTag("ScoreModeTarget"))
            {
                uiManager.explanationUIText.text = uiManager.AnotherModeText(ModeType.ScoreMode, uiManager.AnotherModeTextFile);
            }
            else
            {
                Debug.Log("呼ばれた");
                uiManager.explanationUIText.text = uiManager.AnotherModeText(ModeType.None, uiManager.AnotherModeTextFile);
            }
        }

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
    public void InputHandler(AnimationHandler animationHandler, Transform shootingPoint, GameObject bullet)
    {
        //銃を撃つアニメーションを持つメソッドを呼び出す
        GunMoveAnimation(animationHandler);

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
        Vector3 directionWithSpread = directionWithoutSpread;
        //弾を生成
        GameObject currentBullet = Instantiate(bullet, shootingPoint.position, Quaternion.identity);
        //弾を前方に向かせる
        currentBullet.transform.forward = directionWithSpread.normalized;
        //弾に力を加える
        currentBullet.GetComponent<Rigidbody>().AddForce(directionWithSpread.normalized * shootForce, ForceMode.Impulse);

    }
    private void UIActivity(bool isMouseIlustActivity, bool isExplanationUITextActivity)
    {
        uiManager.MouseIlust.enabled = isMouseIlustActivity;
        uiManager.IsTextLoading = isExplanationUITextActivity;
    }
}
