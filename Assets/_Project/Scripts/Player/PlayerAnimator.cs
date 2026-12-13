using UnityEngine;

public class PlayerAnimator : MonoBehaviour
{
    public Animator animator;
    public PlayerController controller;
    public PlayerRunner runner;
    public PlayerHazardDetector hazardDetector;
    public Rigidbody2D body;

    public float crossFade = 0.08f;
    public float jumpStartSpeed = 4f;
    public float runSpeedForNormalPlayback = 8f;
    public float maxRunPlaybackSpeed = 1.8f;

    private string currentState;
    private bool deathFinished;

    void Update()
    {
        if (hazardDetector.isDead)
        {
            PlayDeath();
            return;
        }

        animator.speed = 1f;

        if (controller.isSliding)
            ChangeState("Roll");
        else if (!controller.isGrounded)
            PlayJump();
        else if (runner.currentSpeed > 0.01f)
            PlayRun();
        else
            ChangeState("Idle");
    }

    void PlayRun()
    {
        animator.speed = Mathf.Clamp(runner.currentSpeed / runSpeedForNormalPlayback, 0.5f, maxRunPlaybackSpeed);
        ChangeState("Run");
    }

    void PlayJump()
    {
        float upSpeed = body.linearVelocity.y;

        if (upSpeed > jumpStartSpeed)
            ChangeState("Jump P1 (Start)");
        else if (upSpeed > 0f)
            ChangeState("Jump P2 (In Air)");
        else
            ChangeState("Jump P3 (Fall)");
    }

    void PlayDeath()
    {
        if (deathFinished)
            return;

        animator.speed = 1f;
        ChangeState("Death");

        AnimatorStateInfo stateInfo = animator.GetCurrentAnimatorStateInfo(0);
        if (stateInfo.IsName("Death") && stateInfo.normalizedTime >= 1f)
        {
            animator.Play("Death", 0, 0.999f);
            animator.speed = 0f;
            deathFinished = true;
        }
    }

    void ChangeState(string newState)
    {
        if (newState == currentState)
            return;

        currentState = newState;
        animator.CrossFadeInFixedTime(newState, crossFade, 0);
    }
}
