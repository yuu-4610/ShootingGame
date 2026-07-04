using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;


public class BulletPrefab : MonoBehaviour
{
    //トンネル現象＝高速で当たり判定をするとすり抜けることがある
    //トンネル現象が起こるため、RigidBodyのCollisionDetectionをContinuousにする
    //rb.collisionDetectionMode = CollisionDetectionMode.Continuous
    [SerializeField] GameObject bulletHolePrefab;
    // Start is called before the first frame update
    void Start()
    {
        //コライダーにあたらなかった時用
        Destroy(gameObject, 1f);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    void Destroyer(GameObject destoryObject)
    {
        //オブジェクトにあたったら消す
        Destroy(destoryObject);
    }
    void judgeShot()
    {
        //当たったオブジェクトに弾痕を残す
        RaycastHit hitInfo;
        if(Physics.Raycast(transform.position, transform.forward, out hitInfo))
        {
            var decalPos = hitInfo.point + hitInfo.normal * 0.01f;
            var decalRot = Quaternion.FromToRotation(-bulletHolePrefab.transform.forward, hitInfo.normal);
            Instantiate(bulletHolePrefab, decalPos, decalRot);
        }
    }
    private void OnCollisionEnter(Collision collision)
    {
        //弾痕を残すオブジェクトに当たったら
        if(collision.gameObject.layer == 7)
        {
            judgeShot();
        }
        //何かしらのオブジェクトにあたったら
        Destroyer(this.gameObject);
    }
}
