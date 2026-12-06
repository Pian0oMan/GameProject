/***************************************************************
*file: CameraFollow.cs
*author: Pedro Mejia
*class: CS 4700 – Game Development
*assignment: Final Program
*date last modified: 12/5/2026
*
*purpose: This script makes the camera smoothly follow the player. If a
*LevelBounds box is assigned, the camera never shows past its edges.
*
****************************************************************/
using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    [SerializeField] private Transform target;
    [SerializeField] private float smoothSpeed = 5f;
    [SerializeField] private Vector3 offset = new Vector3(0f, 1f, -10f);
    [Tooltip("Optional: drag the LevelBounds box here and the camera will never show past its edges")]
    [SerializeField] private BoxCollider2D levelBounds;

    private Camera cam;

    //function: Start
    //purpose: finds the Camera component on this object
    private void Start()
    {
        cam = GetComponent<Camera>();
    }

    //function: LateUpdate
    //purpose: after everything has moved this frame, glides the camera
    //toward the target and keeps it inside the level bounds
    private void LateUpdate()
    {
        if (target == null) return;

        Vector3 desiredPosition = target.position + offset;
        Vector3 newPosition = Vector3.Lerp(transform.position, desiredPosition, smoothSpeed * Time.deltaTime);

        if (levelBounds != null)
        {
            newPosition = clampToBounds(newPosition);
        }

        transform.position = newPosition;
    }

    //function: clampToBounds
    //purpose: keeps the camera's view inside the level bounds (stops at the
    //edges of the world); centers on the level if the view is bigger than it
    private Vector3 clampToBounds(Vector3 position)
    {
        Bounds b = levelBounds.bounds;

        // Half of what the camera can see
        float halfHeight = cam.orthographicSize;
        float halfWidth = halfHeight * cam.aspect;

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
