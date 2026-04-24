using UnityEngine;

public class AnimationController : MonoBehaviour
{
    public Animator anim;

    // Play ANY animation by name
    public void PlayAnim(string animName)
    {
        anim.Play(animName);
    }

    // Optional: separate functions (if you prefer buttons like this)
    public void PlayCPR()
    {
        anim.Play("CPR");
    }

    public void PlayArm()
    {
        anim.Play("ArmStretch");
    }

    public void PlayNeck()
    {
        anim.Play("NeckStretch");
    }
}