using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    public Transform target;
    public float lookAhead = 5f;

    void LateUpdate()
    {
        Vector3 cameraPosition = transform.position;
        cameraPosition.x = target.position.x + lookAhead;
        transform.position = cameraPosition;
    }
}
