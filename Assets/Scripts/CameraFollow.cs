using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    public Transform target;
    public float smoothSpeed = 5f;
    public Vector3 offset = new Vector3(0f, 1f, -10f);

    [Tooltip("Optional: drag the LevelBounds box here and the camera will never show past its edges")]
    public BoxCollider2D levelBounds;

    private Camera cam;

    void Start()
    {
        cam = GetComponent<Camera>();
    }

    void LateUpdate()
    {
        if (target == null) return;

        Vector3 desiredPosition = target.position + offset;
        Vector3 newPosition = Vector3.Lerp(transform.position, desiredPosition, smoothSpeed * Time.deltaTime);

        if (levelBounds != null)
        {
            newPosition = ClampToBounds(newPosition);
        }

        transform.position = newPosition;
    }

    // Keeps the camera's view inside the level bounds (stops at the edges of the world)
    Vector3 ClampToBounds(Vector3 position)
    {
        Bounds b = levelBounds.bounds;

        // Half of what the camera can see
        float halfHeight = cam.orthographicSize;
        float halfWidth = halfHeight * cam.aspect;

        // If the view is bigger than the level in a direction, just center on the level
        if (halfWidth * 2f >= b.size.x)
            position.x = b.center.x;
        else
            position.x = Mathf.Clamp(position.x, b.min.x + halfWidth, b.max.x - halfWidth);

        if (halfHeight * 2f >= b.size.y)
            position.y = b.center.y;
        else
            position.y = Mathf.Clamp(position.y, b.min.y + halfHeight, b.max.y - halfHeight);

        return position;
    }
}
