using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    public float moveSpeed = 1f;
    public float jumpSpeed = 1.9f;

    private Rigidbody2D rb;
    private ContactPoint2D[] contacts = new ContactPoint2D[10];

    private bool facingRight = true;

    public void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    public void Update()
    {
        // Left/right movement
        float xAxis = Input.GetAxisRaw("Horizontal");
        rb.linearVelocity = new Vector2(xAxis * moveSpeed, rb.linearVelocityY);

        // Only jump when standing on the ground (no infinite jumps)
        if (Input.GetKeyDown(KeyCode.Space) && IsGrounded())
        {
            rb.linearVelocity = new Vector2(rb.linearVelocityX, jumpSpeed);
        }

    }

    // Grounded = touching something whose surface is underneath us
    // (works for floors and platforms, ignores walls and ceilings)
    public bool IsGrounded()
    {
        int count = rb.GetContacts(contacts);
        for (int i = 0; i < count; i++)
        {
            if (contacts[i].normal.y > 0.5f) return true;
        }
        return false;
    }

    public float GetXAxis()
    {
        return Input.GetAxisRaw("Horizontal");
    }

    public float GetYVelocity()
    {
        return rb.linearVelocity.y;
    }

    public bool IsFacingRight()
    {
        // Remember which way we're facing (stays the same when you stop)
        if (GetXAxis() > 0) facingRight = true;
        else if (GetXAxis() < 0) facingRight = false;
        return facingRight;
    }
}
