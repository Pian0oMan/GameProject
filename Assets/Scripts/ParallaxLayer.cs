/***************************************************************
*file: ParallaxLayer.cs
*author: Pedro Mejia
*class: CS 4700 – Game Development
*assignment: Final Program
*date last modified: 12/5/2026
*
*purpose: This script moves a background/foreground layer at a fraction
*of the camera's speed (parallax) so it looks closer or farther away.
*Looping layers jump ahead by their own width to repeat forever.
*Non-looping layers sit exactly where they were placed when the camera
*reaches them (or reaches Anchor X), and slide slowly from there.
*
****************************************************************/
using UnityEngine;

[RequireComponent(typeof(SpriteRenderer))]
public class ParallaxLayer : MonoBehaviour
{
    [Range(-1f, 1f)]
    [Tooltip("0.9 = far background, 0.5 = midground, -0.2 = foreground in front of player")]
    [SerializeField] private float parallaxFactor = 0.5f;
    [SerializeField] private bool loop = true;

    [Header("Only used when Loop is off")]
    [Tooltip("Off: the layer is exactly where you placed it when the camera reaches it.\nOn: it is exactly where you placed it when the camera is at Anchor X (give several pieces the same Anchor X so they move together without overlapping).")]
    [SerializeField] private bool useAnchorX = false;
    [SerializeField] private float anchorX = 0f;

    private Transform cam;
    private Vector3 lastCamPos;
    private Vector3 startPos;   // where the layer was placed in the editor
    private float spriteWidth;

    //function: Start
    //purpose: remembers the camera, where this layer was placed, and the
    //sprite's width (used for looping)
    private void Start()
    {
        cam = Camera.main.transform;
        lastCamPos = cam.position;
        startPos = transform.position;

        spriteWidth = GetComponent<SpriteRenderer>().bounds.size.x;
    }

    //function: LateUpdate
    //purpose: after the camera moves this frame, moves the layer by
    //parallaxFactor of the camera's movement (looping or anchored)
    private void LateUpdate()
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

        // Jump ahead/back by one sprite width so the background repeats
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
