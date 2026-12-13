using System.Collections.Generic;
using UnityEngine;

public class PlayerHazardDetector : MonoBehaviour
{
    public GameManager gameManager;
    public float fallDeathHeight = -4f;

    [HideInInspector] public bool isDead;
    [HideInInspector] public bool shieldOn;

    private Collider2D playerCollider;
    private List<Collider2D> ignoredObstacles = new List<Collider2D>();

    void Awake()
    {
        playerCollider = GetComponent<Collider2D>();
    }

    void FixedUpdate()
    {
        if (transform.position.y < fallDeathHeight)
            Die(HazardKind.Pitfall);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        Hazard hazard = other.GetComponentInParent<Hazard>();
        if (hazard == null)
            return;

        if (hazard.kind == HazardKind.Obstacle && shieldOn)
            return;

        Die(hazard.kind);
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        Hazard hazard = collision.collider.GetComponentInParent<Hazard>();
        if (hazard == null)
            return;

        if (hazard.safeToStandOn && LandedOnTop(collision))
            return;

        if (hazard.kind == HazardKind.Obstacle && shieldOn)
        {
            Physics2D.IgnoreCollision(playerCollider, collision.collider, true);
            ignoredObstacles.Add(collision.collider);
            return;
        }

        Die(hazard.kind);
    }

    public void RestoreIgnoredCollisions()
    {
        foreach (Collider2D obstacle in ignoredObstacles)
            Physics2D.IgnoreCollision(playerCollider, obstacle, false);

        ignoredObstacles.Clear();
    }

    void Die(HazardKind cause)
    {
        if (isDead)
            return;

        isDead = true;
        GetComponent<PlayerController>().StopControl();
        gameManager.EndRun(cause);
    }

    bool LandedOnTop(Collision2D collision)
    {
        for (int i = 0; i < collision.contactCount; i++)
        {
            if (collision.GetContact(i).normal.y < 0.5f)
                return false;
        }

        return collision.contactCount > 0;
    }
}
