using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MirrorCamera : MonoBehaviour
{
    public Transform mirrorPlane;
    private Camera mirrorCam;
    // Start is called before the first frame update
    void Start()
    {
        mirrorCam = GetComponent<Camera>();
    }

    // Update is called once per frame
    void Update()
    {
        if (!mirrorPlane) return;

        //‹¾‚ÌˆÊ’u‚ÆŒü‚«‚©‚ç”½“]ƒJƒƒ‰‚Ì‹“_‚ğŒvZ
        Vector3 mirrorNormal = mirrorPlane.forward;
        Vector3 camPosition = Camera.main.transform.position;
        Vector3 reflectedPosition = camPosition - 2 * Vector3.Dot(camPosition - mirrorPlane.position, mirrorNormal) * mirrorNormal;
        mirrorCam.transform.position = reflectedPosition;

        //‹¾–Ê‚ğŠî€‚É‹ü•ûŒü‚ğ”½“]
        Vector3 forwardDir = Camera.main.transform.forward;
        Vector3 reflectedDir = forwardDir - 2 * Vector3.Dot(forwardDir, mirrorNormal) * mirrorNormal;
        mirrorCam.transform.forward = reflectedDir;
    }
}
