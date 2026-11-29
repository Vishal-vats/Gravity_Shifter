using UnityEngine;

public class PlayerAnimation : MonoBehaviour
{
    [SerializeField] private Animator animator;

    private const string JUMPING = "Jumping";
    private const string DASHING = "Dashing";
    private const string RUNNING = "Running";
    private const string FALLING = "Falling";

    private float running = 0f;

    private void Update()
    {
        RunningAnimation();
        FallingAnimation();
        JumpAnimation();
        DashAnimation();
    }


    private void JumpAnimation()
    {
        animator.SetBool(JUMPING,AllReferenceScript.Instance.player.GetIsJumping());
    }

    private void FallingAnimation()
    {
        animator.SetBool(FALLING, AllReferenceScript.Instance.player.GetIsFalling());
    }

    private void DashAnimation()
    {
        animator.SetBool(DASHING, AllReferenceScript.Instance.player.IsPlayerDashing());
    }

    private void RunningAnimation()
    {
        animator.SetFloat(RUNNING, AllReferenceScript.Instance.gradualSpeedIncreaser.GetMoveSpeedNormalized02());
    }

}
