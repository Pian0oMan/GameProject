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

    void Start()
    {
        cam = Camera.main.transform;
        lastCamPos = cam.position;

        spriteWidth = GetComponent<SpriteRenderer>().bounds.size.x;
    }

    void LateUpdate()
    {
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