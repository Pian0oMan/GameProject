/***************************************************************
*file: BossMovement.cs
*author: Craig Takahashi
*class: CS 4700 – Game Development
*assignment: Final Program
*date last modified: 12/5/2026
*
*purpose: This script dictates HOW the King Slime boss moves:
*  - facePlayer: turns toward the player and plays the KingSlimeLeft /
*    KingSlimeRight animation.
*  - slideTowardPlayer: slides along the ground toward the player.
*  - jumpAtPlayer: jumps at the player.
*BossAttack.cs is the "brain" that decides when to do each of these.
*
****************************************************************/
using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(Collider2D))]
public class BossMovement : MonoBehaviour
{
    private const int MAX_CONTACTS = 10;
    private const float FACE_DEAD_ZONE = 0.1f;   // ignore tiny left/right differences
    private const string LEFT_ANIMATION = "KingSlimeLeft";
    private const string RIGHT_ANIMATION = "KingSlimeRight";

    [Header("References")]
    [Tooltip("Leave empty to find the Player automatically")]
    [SerializeField] private Transform player;

    [Header("Movement")]
    [Tooltip("How fast the boss slides toward the player on the ground")]
    [SerializeField] private float moveSpeed = 1.2f;
    [Tooltip("x = how fast it jumps sideways at the player, y = how high")]
    [SerializeField] private Vector2 jumpVelocity = new Vector2(3f, 6f);

    private Rigidbody2D rb;
    private Collider2D col;
    private Animator anim;
    private ContactPoint2D[] contacts;
    private bool facingRight;
    private string currentAnim;

    //function: Awake
    //purpose: Unity calls this first; sets the starting values, finds the
    //components, and finds the player if the slot is empty
    private void Awake()
    {
        contacts = new ContactPoint2D[MAX_CONTACTS];
        facingRight = false;
        currentAnim = "";

        rb = GetComponent<Rigidbody2D>();
        col = GetComponent<Collider2D>();
        anim = GetComponent<Animator>();

        if (player == null)
        {
            PlayerMovement p = FindFirstObjectByType<PlayerMovement>();
            if (p != null) player = p.transform;
        }
    }

    //function: getPlayer
    //purpose: returns the player's Transform (null if there is no player)
    public Transform getPlayer()
    {
        return player;
    }

    //function: getBounds
    //purpose: returns the boss collider's bounds in world space
    public Bounds getBounds()
    {
        return col.bounds;
    }

    //function: isFacingRight
    //purpose: returns true if the boss is facing right
    public bool isFacingRight()
    {
        return facingRight;
    }

    //function: facePlayer
    //purpose: turns toward the player and plays the matching animation
    public void facePlayer()
    {
        if (player == null) return;

        float dx = player.position.x - transform.position.x;
        if (dx > FACE_DEAD_ZONE) facingRight = true;
        else if (dx < -FACE_DEAD_ZONE) facingRight = false;
        playAnim(facingRight ? RIGHT_ANIMATION : LEFT_ANIMATION);
    }

    //function: slideTowardPlayer
    //purpose: slides along the ground toward the player (stops when right
    //underneath/above them); keeps the current up/down speed
    public void slideTowardPlayer()
    {
        if (player == null) return;

        float dx = player.position.x - transform.position.x;
        float dir = facingRight ? 1f : -1f;
        float speed = Mathf.Abs(dx) > FACE_DEAD_ZONE ? moveSpeed * dir : 0f;
        rb.linearVelocity = new Vector2(speed, rb.linearVelocityY);
    }

    //function: jumpAtPlayer
    //purpose: jumps toward the side the boss is facing
    public void jumpAtPlayer()
    {
        float dir = facingRight ? 1f : -1f;
        rb.linearVelocity = new Vector2(jumpVelocity.x * dir, jumpVelocity.y);
    }

    //function: stopAndReset
    //purpose: stops all movement; called when the boss dies
    public void stopAndReset()
    {
        rb.linearVelocity = Vector2.zero;
    }

    //function: isGrounded
    //purpose: returns true if the boss is touching a surface underneath it
    public bool isGrounded()
    {
        int count = rb.GetContacts(contacts);
        for (int i = 0; i < count; i++)
        {
            if (contacts[i].normal.y > 0.5f) return true;
        }
        return false;
    }

    //function: playAnim
    //purpose: plays the named animation state, only if it isn't already playing
    private void playAnim(string animName)
    {
        if (anim == null || animName == currentAnim) return;
        anim.Play(animName);
        currentAnim = animName;
    }
}
