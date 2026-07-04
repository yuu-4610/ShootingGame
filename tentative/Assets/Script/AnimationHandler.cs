using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AnimationHandler
{
    private Animator animator;

    public AnimationHandler(Animator animator)
    {
        this.animator = animator;
    }
    //çÃóp
    public void GunMovement()
    {
        animator.SetTrigger("GunActionTrigger");
    }
    public void GunPouse(bool isGun)
    {
        animator.SetBool("isGunPouse", isGun);
    }
}
