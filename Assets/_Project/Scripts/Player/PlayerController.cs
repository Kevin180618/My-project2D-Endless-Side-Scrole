using UnityEngine;

[RequireComponent(typeof(Rigidbody2D), typeof(CapsuleCollider2D))]
public class PlayerController : MonoBehaviour
{
    [Header("Jump")]
    public float jumpSpeed = 13.6f;
    public float jumpBufferTime = 0.12f;
    public float coyoteTime = 0.1f;

    [Header("Slide")]
    public float slideDuration = 0.7f;
    public float slideHeight = 0.8f;
    public float fastFallSpeed = 20f;

    [HideInInspector] public bool isGrounded;
    [HideInInspector] public bool isSliding;
    private bool isStopped;

    private Rigidbody2D body;
    private CapsuleCollider2D capsule;
    private float standingHeight;
    private bool touchingGround;
    private bool slideOnLanding;
    private float jumpBufferTimer;
    private float coyoteTimer;
    private float slideTimer;

    void Awake()
    {
        body = GetComponent<Rigidbody2D>();
        capsule = GetComponent<CapsuleCollider2D>();
        standingHeight = capsule.size.y;
    }

    public void PressJump()
    {
        jumpBufferTimer = jumpBufferTime;
    }

    public void PressSlide()
    {
        if (isGrounded)
        {
            StartSlide();
        }
        else
        {
            float fallSpeed = Mathf.Min(body.linearVelocity.y, -fastFallSpeed);
            body.linearVelocity = new Vector2(body.linearVelocity.x, fallSpeed);
            slideOnLanding = true;
        }
    }

    public void StopControl()
    {
        isStopped = true;
    }
    void FixedUpdate()
    {
        isGrounded = touchingGround && body.linearVelocity.y <= 0.01f;
        touchingGround = false;

        if (isStopped)
        {
            if (isGrounded)
                body.linearVelocity = new Vector2(0f, body.linearVelocity.y);

            return;
        }

        if (isGrounded)
            coyoteTimer = coyoteTime;
        else
            coyoteTimer -= Time.fixedDeltaTime;

        if (isGrounded && slideOnLanding)
            StartSlide();

        if (jumpBufferTimer > 0f)
        {
            jumpBufferTimer -= Time.fixedDeltaTime;

            if (coyoteTimer > 0f)
                Jump();
        }

        if (isSliding)
        {
            slideTimer -= Time.fixedDeltaTime;

            if (slideTimer <= 0f && CanStandUp())
                EndSlide();
        }
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        CheckGround(collision);
    }

    void OnCollisionStay2D(Collision2D collision)
    {
        CheckGround(collision);
    }

    void CheckGround(Collision2D collision)
    {
        for (int i = 0; i < collision.contactCount; i++)
        {
            if (collision.GetContact(i).normal.y > 0.7f)
                touchingGround = true;
        }
    }

    void Jump()
    {
        if (isSliding)
            EndSlide();

        body.linearVelocity = new Vector2(body.linearVelocity.x, jumpSpeed);
        isGrounded = false;
        slideOnLanding = false;
        jumpBufferTimer = 0f;
        coyoteTimer = 0f;
    }

    void StartSlide()
    {
        isSliding = true;
        slideOnLanding = false;
        slideTimer = slideDuration;
        SetHeight(slideHeight);
    }

    void EndSlide()
    {
        isSliding = false;
        SetHeight(standingHeight);
    }

    void SetHeight(float height)
    {
        capsule.size = new Vector2(capsule.size.x, height);
        capsule.offset = new Vector2(capsule.offset.x, height / 2f);
    }

    bool CanStandUp()
    {
        float gap = standingHeight - slideHeight;
        Vector2 center = body.position + new Vector2(0f, slideHeight + gap / 2f);
        Vector2 size = new Vector2(capsule.size.x * 0.9f, gap);

        foreach (Collider2D other in Physics2D.OverlapBoxAll(center, size, 0f))
        {
            if (other.gameObject == gameObject || other.GetComponent<Pickup>() != null)
                continue;

            if (!other.isTrigger || other.GetComponentInParent<Hazard>() != null)
                return false;
        }

        return true;
    }
}
