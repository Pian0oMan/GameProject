using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    public float moveSpeed = 5f;
    public float jumpSpeed = 7f;

    private Rigidbody2D rb;
    private Animator anim;
    private ContactPoint2D[] contacts = new ContactPoint2D[10];

    private bool facingRight = true;
    private string currentAnim = "";

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();
    }

    void Update()
    {
        // Left/right movement
        float xAxis = Input.GetAxisRaw("Horizontal");
        rb.linearVelocity = new Vector2(xAxis * moveSpeed, rb.linearVelocityY);

        // Only jump when standing on the ground (no infinite jumps)
        if (Input.GetKeyDown(KeyCode.Space) && IsGrounded())
        {
            rb.linearVelocity = new Vector2(rb.linearVelocityX, jumpSpeed);
        }

        // Remember which way we're facing (stays the same when you stop)
        if (xAxis > 0) facingRight = true;
        else if (xAxis < 0) facingRight = false;

        // Pick the animation: "Run" or "Idle" + "Right" or "Left"
        string action = (xAxis != 0) ? "Run" : "Idle";
        string direction = facingRight ? "Right" : "Left";
        PlayAnim(action + direction); // e.g. "RunLeft", "IdleRight"
    }

    // Only switches animation when it changes, so it doesn't restart every frame
    void PlayAnim(string animName)
    {
        if (animName == currentAnim) return;
        anim.Play(animName);
        currentAnim = animName;
    }

    // Grounded = touching something whose surface is underneath us
    // (works for floors and platforms, ignores walls and ceilings)
    bool IsGrounded()
    {
        int count = rb.GetContacts(contacts);
        for (int i = 0; i < count; i++)
        {
            if (contacts[i].normal.y > 0.5f) return true;
        }
        return false;
    }
}
