/***************************************************************
*file: PlayerMovement.cs
*author: Aleksandr Andriyan and Edwin Diaz
*class: CS 4700 – Game Development
*assignment: Final Program
*date last modified: 12/5/2026
*
*purpose: This script moves the player: walking left/right, jumping only
*when on the ground, fast falling with S, dashing with Left Shift, and
*being knocked back when hit. It also plays the footstep sound while
*walking on the ground.
*
****************************************************************/
using System.Collections;
using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    private const int MAX_CONTACTS = 10;

    [SerializeField] private float moveSpeed = 1f;
    [SerializeField] private float jumpSpeed = 1.9f;
    [Tooltip("Untick to start the level facing left")]
    [SerializeField] private bool startFacingRight = true;
    [SerializeField] private AudioSource footsteps;

    [Header("Dash Settings")]
    [SerializeField] private float dashSpeed = 5f;
    [SerializeField] private float dashDuration = .2f;
    [SerializeField] private float dashCooldown = 1f;

    private Rigidbody2D rb;
    private ContactPoint2D[] contacts;
    private bool facingRight;
    private float knockbackTimer;
    private bool isDashing;
    private bool canDash;
    private Vector2 moveDirection;

    //function: Awake
    //purpose: Unity calls this first; sets the starting values
    private void Awake()
    {
        contacts = new ContactPoint2D[MAX_CONTACTS];
        facingRight = startFacingRight;
        knockbackTimer = 0f;
        isDashing = false;
        canDash = true;
        moveDirection = Vector2.zero;
    }

    //function: Start
    //purpose: finds the player's Rigidbody2D
    private void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    //function: Update
    //purpose: reads the keyboard every frame and moves, jumps, fast falls or
    //dashes; also starts/stops the footstep sound
    private void Update()
    {
        if (isDashing)
        {
            return;
        }

        // While being knocked back, ignore the keyboard so the knockback isn't cancelled
        if (knockbackTimer > 0f)
        {
            knockbackTimer -= Time.deltaTime;
            return;
        }

        // Left/right movement
        float xAxis = Input.GetAxisRaw("Horizontal");
        rb.linearVelocity = new Vector2(xAxis * moveSpeed, rb.linearVelocityY);

        moveDirection = new Vector2(xAxis, 0f).normalized;

        // Footsteps: play while moving on the ground, stop otherwise
        if (footsteps != null)
        {
            bool walking = xAxis != 0 && isGrounded();
            if (walking && !footsteps.isPlaying) footsteps.Play();
            else if (!walking && footsteps.isPlaying) footsteps.Stop();
        }

        // Only jump when standing on the ground (no infinite jumps)
        if (Input.GetKeyDown(KeyCode.Space) && isGrounded())
        {
            rb.linearVelocity = new Vector2(rb.linearVelocityX, jumpSpeed);
        }

        // When the player presses S in the air, they start to fast fall
        if (Input.GetKeyDown(KeyCode.S) && !isGrounded())
        {
            rb.linearVelocity = new Vector2(rb.linearVelocityX, -jumpSpeed);
        }

        if (Input.GetKeyDown(KeyCode.LeftShift) && canDash)
        {
            StartCoroutine(dash());
        }
    }

    //function: knockback
    //purpose: called by PlayerHealth when hit; launches the player with the
    //given velocity and takes away control for duration seconds
    public void knockback(Vector2 velocity, float duration)
    {
        rb.linearVelocity = velocity;
        knockbackTimer = duration;
    }

    //function: isGrounded
    //purpose: returns true if the player is touching something whose surface
    //is underneath them (works for floors and platforms, ignores walls and ceilings)
    public bool isGrounded()
    {
        int count = rb.GetContacts(contacts);
        for (int i = 0; i < count; i++)
        {
            if (contacts[i].normal.y > 0.5f) return true;
        }
        return false;
    }

    //function: getXAxis
    //purpose: returns the left/right input (-1, 0 or 1)
    public float getXAxis()
    {
        return Input.GetAxisRaw("Horizontal");
    }

    //function: getYVelocity
    //purpose: returns how fast the player is moving up (+) or down (-)
    public float getYVelocity()
    {
        return rb.linearVelocity.y;
    }

    //function: isFacingRight
    //purpose: returns true if the player faces right; remembers the last
    //direction pressed, so it stays the same when the player stops
    public bool isFacingRight()
    {
        if (getXAxis() > 0) facingRight = true;
        else if (getXAxis() < 0) facingRight = false;
        return facingRight;
    }

    //function: dash
    //purpose: shoots the player sideways with no gravity for dashDuration
    //seconds, then waits dashCooldown seconds before another dash is allowed
    private IEnumerator dash()
    {
        canDash = false;
        isDashing = true;

        float originalGravityScale = rb.gravityScale;
        rb.gravityScale = 0f;

        rb.linearVelocity = new Vector2(moveDirection.x * dashSpeed, 0f);
        yield return new WaitForSeconds(dashDuration);
        rb.gravityScale = originalGravityScale;
        isDashing = false;

        yield return new WaitForSeconds(dashCooldown);
        canDash = true;
    }
}
