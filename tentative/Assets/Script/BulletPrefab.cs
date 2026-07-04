using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BulletPrefab : MonoBehaviour
{
    int count;
    // Start is called before the first frame update
    void Start()
    {
        //コライダーにあたらなかった時用
        Destroy(gameObject, 1f);
        count = 0;
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    void Destroyer()
    {
        //オブジェクトにあたったら消す
        Destroy(this.gameObject);
    }
    private void OnCollisionEnter(Collision collision)
    {
        Destroyer();
    }
}
