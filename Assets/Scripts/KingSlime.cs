using UnityEngine;

// The King Slime boss.
// - Sleeps until the player comes within Wake Up Range
// - Then slides toward the player, and every Jump Interval seconds jumps at them
// - Faces the player (plays KingSlimeLeft / KingSlimeRight)
// - Damage to the player comes from SlimeDamage, health/flash/death from SlimeHealth
// - When it dies, Unlock On Death gets switched on (e.g. the level exit)
[RequireComponent(typeof(Rigidbody2D))]
public class KingSlime : MonoBehaviour
{
    [Header("Target")]
    [Tooltip("Leave empty to find the Player automatically")]
    public Transform player;
    public float wakeUpRange = 6f;

    [Header("Movement")]
    public float moveSpeed = 1.2f;
    public float jumpInterval = 2.5f;
    [Tooltip("x = how fast it jumps sideways at you, y = how high")]
    public Vector2 jumpVelocity = new Vector2(3f, 6f);

    [Header("When defeated")]
    [Tooltip("This object is hidden until the boss dies (drag the level exit here)")]
    public GameObject unlockOnDeath;

    private Rigidbody2D rb;
    private Animator anim;
    private SlimeHealth health;
    private ContactPoint2D[] contacts = new ContactPoint2D[10];

    private bool awake = false;
    private bool facingRight = false;
    private bool defeated = false;
    private float nextJumpTime;
    private string currentAnim = "";

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();
        health = GetComponent<SlimeHealth>();

        if (player == null)
        {
            PlayerMovement p = FindFirstObjectByType<PlayerMovement>();
            if (p != null) player = p.transform;
        }

        if (unlockOnDeath != null)
            unlockOnDeath.SetActive(false);
    }

    void Update()
    {
        // Dead: open the exit once, then stop doing anything
        if (health != null && health.health <= 0)
        {
            if (!defeated)
            {
                defeated = true;
                rb.linearVelocity = Vector2.zero;
                if (unlockOnDeath != null) unlockOnDeath.SetActive(true);
                print("King Slime defeated!");
            }
            return;
        }

        if (player == null) return;

        float dx = player.position.x - transform.position.x;

        // Face the player
        if (dx > 0.1f) facingRight = true;
        else if (dx < -0.1f) facingRight = false;
        PlayAnim(facingRight ? "KingSlimeRight" : "KingSlimeLeft");

        // Wake up when the player gets close
        if (!awake)
        {
            if (Vector2.Distance(transform.position, player.position) < wakeUpRange)
            {
                awake = true;
                nextJumpTime = Time.time + 1f;   // short pause before the first jump
                print("The King Slime wakes up!");
            }
            return;
        }

        // Only control movement while on the ground (in the air it follows its jump arc)
        if (!IsGrounded()) return;

        float dir = facingRight ? 1f : -1f;

        if (Time.time >= nextJumpTime)
        {
            // Jump at the player
            rb.linearVelocity = new Vector2(jumpVelocity.x * dir, jumpVelocity.y);
            nextJumpTime = Time.time + jumpInterval;
        }
        else
        {
            // Slide toward the player (stop if right underneath/above them)
            float speed = Mathf.Abs(dx) > 0.1f ? moveSpeed * dir : 0f;
            rb.linearVelocity = new Vector2(speed, rb.linearVelocityY);
        }
    }

    // Standing on something = touching a surface underneath us
    bool IsGrounded()
    {
        int count = rb.GetContacts(contacts);
        for (int i = 0; i < count; i++)
        {
            if (contacts[i].normal.y > 0.5f) return true;
        }
        return false;
    }

    void PlayAnim(string animName)
    {
        if (anim == null || animName == currentAnim) return;
        anim.Play(animName);
        currentAnim = animName;
    }

    // Shows the wake-up range in the Scene view when the boss is selected
    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, wakeUpRange);
    }
}
