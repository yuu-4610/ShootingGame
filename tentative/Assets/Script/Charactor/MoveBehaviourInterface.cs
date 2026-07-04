using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public interface MoveBehaviourInterface
{
    // Start is called before the first frame update
    public void GunPouse(AnimationHandler animationHandler, bool isGun);
    //ƒJƒƒ‰‚Ì‰ñ“]î•ñ
    public void CharaPerspectiveRotation(GameObject gameObject);
    //e‚ğŒ‚‚Âˆ—
    public void InputHandler(AnimationHandler animationHandler, Transform shootingPoint, GameObject bullet, GameObject cameraObject);
}
