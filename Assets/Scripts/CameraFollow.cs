using UnityEngine;

// Put this on the Main Camera. It smoothly follows the player but never shows outside the map.
public class CameraFollow : MonoBehaviour
{
    public Transform target;
    public Vector2 offset = new Vector2(0f, 1.5f);
    public float smoothTime = 0.15f;

    [Header("Map Edges")]
    public Vector2 mapMin; // bottom left corner of the map
    public Vector2 mapMax; // top right corner of the map

    Camera cam;
    Vector3 velocity;

    void Awake()
    {
        cam = GetComponent<Camera>();
    }

    void LateUpdate()
    {
        transform.position = Vector3.SmoothDamp(transform.position, TargetPosition(), ref velocity, smoothTime);
    }

    // jump straight to the player (used after respawning)
    public void SnapToTarget()
    {
        transform.position = TargetPosition();
        velocity = Vector3.zero;
    }

    Vector3 TargetPosition()
    {
        // half of what the camera can see, so the edge of the screen stops at the edge of the map
        float halfHeight = cam.orthographicSize;
        float halfWidth = halfHeight * cam.aspect;

        float x = Mathf.Clamp(target.position.x + offset.x, mapMin.x + halfWidth, mapMax.x - halfWidth);
        float y = Mathf.Clamp(target.position.y + offset.y, mapMin.y + halfHeight, mapMax.y - halfHeight);
        return new Vector3(x, y, transform.position.z);
    }
}
