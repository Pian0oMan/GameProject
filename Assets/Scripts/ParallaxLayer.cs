using UnityEngine;

[RequireComponent(typeof(SpriteRenderer))]
public class ParallaxLayer : MonoBehaviour
{
    private Transform cam;
    private Vector3 lastCamPos;
    private float spriteWidth;

    [Range(-1f, 1f)]
    [Tooltip("0.9 = far background, 0.5 = midground, -0.2 = foreground in front of player")]
    public float parallaxFactor = 0.5f;
    public bool loop = true;

    [Header("Only used when Loop is off")]
    [Tooltip("Off: the layer is exactly where you placed it when the camera reaches it.\nOn: it is exactly where you placed it when the camera is at Anchor X (give several pieces the same Anchor X so they move together without overlapping).")]
    public bool useAnchorX = false;
    public float anchorX = 0f;

    private Vector3 startPos;   // where the layer was placed in the editor

    void Start()
    {
        cam = Camera.main.transform;
        lastCamPos = cam.position;
        startPos = transform.position;

        spriteWidth = GetComponent<SpriteRenderer>().bounds.size.x;
    }

    void LateUpdate()
    {
        if (!loop)
        {
            // Sits where you placed it when the camera is lined up with the anchor,
            // and slides by parallaxFactor as the camera moves away from that spot.
            float anchor = useAnchorX ? anchorX : startPos.x;
            float x = startPos.x + (cam.position.x - anchor) * parallaxFactor;
            transform.position = new Vector3(x, transform.position.y, transform.position.z);
            return;
        }

        Vector3 deltaMovement = cam.position - lastCamPos;
        transform.position += new Vector3(deltaMovement.x * parallaxFactor, 0f, 0f);
        lastCamPos = cam.position;
        float relativeDist = cam.position.x - transform.position.x;
        
        if (loop )
        {
           if (relativeDist > spriteWidth)
            {
            transform.position += new Vector3(spriteWidth, 0f, 0f);
            }
            else if (relativeDist < -spriteWidth)
            {
            transform.position -= new Vector3(spriteWidth, 0f, 0f);
            }  
        }
       
    }
}