using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class PlayerRunner : MonoBehaviour
{
    public float startSpeed = 6f;
    public float maxSpeed = 14f;
    public float speedGainPerUnit = 0.02f;

    [HideInInspector] public float currentSpeed;
    [HideInInspector] public float distance;

    private Rigidbody2D body;
    private float startX;
    private bool isRunning;

    void Start()
    {
        body = GetComponent<Rigidbody2D>();
        startX = body.position.x;
        isRunning = true;
    }

    void FixedUpdate()
    {
        if (!isRunning)
            return;

        distance = Mathf.Max(0f, body.position.x - startX);
        currentSpeed = Mathf.Min(startSpeed + speedGainPerUnit * distance, maxSpeed);
        body.linearVelocity = new Vector2(currentSpeed, body.linearVelocity.y);
    }

    public void StopRun()
    {
        isRunning = false;
        currentSpeed = 0f;
        body.linearVelocity = new Vector2(0f, body.linearVelocity.y);
    }
}
