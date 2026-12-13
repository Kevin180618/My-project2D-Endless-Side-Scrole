using UnityEngine;

public class Pickup : MonoBehaviour
{
    public PickupKind kind = PickupKind.Coin;
    public int value = 1;
    public float spinSpeed = 180f;
    public float bobHeight = 0.1f;

    [HideInInspector] public PickupSpawner spawner;

    private Vector3 startPosition;
    private float timeOffset;

    public void PlaceAt(Vector2 position)
    {
        transform.position = position;
        startPosition = position;
        timeOffset = Random.Range(0f, 10f);
    }

    void Update()
    {
        float time = Time.time + timeOffset;

        if (kind == PickupKind.Coin)
        {
            Vector3 scale = transform.localScale;
            scale.x = scale.y * Mathf.Cos(time * spinSpeed * Mathf.Deg2Rad);
            transform.localScale = scale;
        }

        transform.position = startPosition + Vector3.up * Mathf.Sin(time * 4f) * bobHeight;
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        PickupCollector collector = other.GetComponentInParent<PickupCollector>();

        if (collector != null && collector.TryCollect(this))
            spawner.RemovePickup(this);
    }
}
