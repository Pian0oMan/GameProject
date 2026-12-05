using System.Collections;
using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    public float moveSpeed = 1f;
    public float jumpSpeed = 1.9f;

    private Rigidbody2D rb;
    private ContactPoint2D[] contacts = new ContactPoint2D[10];

    private bool facingRight = true;
    private float knockbackTimer = 0f;
    public AudioSource footsteps;

    [Header("Dash Settings")]
    [SerializeField] private float dashSpeed = 5f;
    [SerializeField] private float dashDuration = 0.2f;
    [SerializeField] private float dashCooldown = 1f;
    private bool isDashing;
    private bool canDash;

    private bool controlsEnabled = true;
    private Vector2 moveDirection;

    public void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        canDash = true;
    }

    public void Update()
    {
        if (!controlsEnabled)
            return;

        if (isDashing)
            return;

        // While being knocked back, ignore keyboard input.
        if (knockbackTimer > 0f)
        {
            knockbackTimer -= Time.deltaTime;
            return;
        }

        float xAxis = Input.GetAxisRaw("Horizontal");
        rb.linearVelocity = new Vector2(xAxis * moveSpeed, rb.linearVelocityY);

        moveDirection = new Vector2(xAxis, 0f).normalized;

        bool walking = xAxis != 0 && IsGrounded();

        if (footsteps != null)
        {
            if (walking && !footsteps.isPlaying)
                footsteps.Play();
            else if (!walking && footsteps.isPlaying)
                footsteps.Stop();
        }

        if (Input.GetKeyDown(KeyCode.Space) && IsGrounded())
            rb.linearVelocity = new Vector2(rb.linearVelocityX, jumpSpeed);

        if (Input.GetKeyDown(KeyCode.S) && !IsGrounded())
            rb.linearVelocity = new Vector2(rb.linearVelocityX, -jumpSpeed);

        if (Input.GetKeyDown(KeyCode.LeftShift) && canDash)
            StartCoroutine(Dash());
    }

    public void SetControlsEnabled(bool enabled)
    {
        controlsEnabled = enabled;

        if (!enabled)
        {
            knockbackTimer = 0f;

            if (rb != null)
                rb.linearVelocity = Vector2.zero;

            if (footsteps != null && footsteps.isPlaying)
                footsteps.Stop();
        }
    }

    public void ResetMovementState()
    {
        knockbackTimer = 0f;
        isDashing = false;
        canDash = true;

        if (rb != null)
            rb.linearVelocity = Vector2.zero;
    }

    public void Knockback(Vector2 velocity, float duration)
    {
        if (!controlsEnabled || rb == null)
            return;

        rb.linearVelocity = velocity;
        knockbackTimer = duration;
    }

    public bool IsGrounded()
    {
        if (rb == null)
            return false;

        int count = rb.GetContacts(contacts);

        for (int i = 0; i < count; i++)
        {
            if (contacts[i].normal.y > 0.5f)
                return true;
        }

        return false;
    }

    public float GetXAxis()
    {
        return controlsEnabled ? Input.GetAxisRaw("Horizontal") : 0f;
    }

    public float GetYVelocity()
    {
        return rb != null ? rb.linearVelocity.y : 0f;
    }

    public bool IsFacingRight()
    {
        if (GetXAxis() > 0)
            facingRight = true;
        else if (GetXAxis() < 0)
            facingRight = false;

        return facingRight;
    }

    private IEnumerator Dash()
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
