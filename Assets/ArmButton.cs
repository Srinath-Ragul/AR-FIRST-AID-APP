using UnityEngine;

public class ArmButton : MonoBehaviour
{
    public Animator armAnimator;

    public void PlayArm()
    {
        armAnimator.Play("ArmStretch"); // exact animation name
    }
}