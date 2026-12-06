/**************************************
 * file BossMovement.cs
 * author Craig Takahashi
 * class 4700 Game Development
 * Final Program
 * Purpose: this script dictates everything about HOW the boss moves.
 *  - Hop:          the boss's normal movement. The boss jumps toward the player.
 *  
 *  - HighJump:     a higher jump that tracks the player while rising, then
 *                  falls under stronger gravity (extra strong if the player
 *                  is directly below). It does not drop straight down; the
 *                  stronger gravity just shortens the jump's overall distance and time. 
 *  - SlamInPlace:  boss jumps straight up, hangs for a moment, then slams down (used for
 *                  the phase 2 wave attack).
 *  - Charge:       Boss pauses, then runs horizontally (slow -> fast) until it hits
 *                  a wall or a closed entrance. This is the boss's ONLY
 *                  purely horizontal movement.
 *
 * BossAttack.cs is the "brain" that decides which of these to run.
 **************************************/
using System.Collections;
using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(Collider2D))]
public class BossMovement : MonoBehaviour {

    [Header("References")]
    [Tooltip("Leave empty to auto-find the object tagged Player")]
    public Transform player;
    
    [Tooltip("Floor layers - used to detect landing")]
    public LayerMask groundMask;
   
    [Tooltip("Walls and CLOSED boss-room entrances - jumps bounce off these and a charge ends when it hits them")]
    public LayerMask wallMask;
    
    [Tooltip("Turn on if the boss sprite is drawn facing right")]
    public bool spriteFacesRight = true;

    [Header("Hop (normal movement)")]
    [Tooltip("How high a normal hop goes, in Unity units. Match this to the player's jump height.")]
    public float hopHeight = 3f;
    
    [Tooltip("Horizontal speed while in the air during a hop")]
    public float hopSpeed = 4f;

    [Header("High Jump Attack")]
    public float highJumpHeight = 6f;
    
    [Tooltip("Horizontal speed during the high jump (it follows the player while rising)")]
    public float highJumpSpeed = 5f;
    
    [Tooltip("Gravity multiplier while falling. Higher = shorter, snappier jump.")]
    public float highJumpFallGravity = 2.5f;
    
    [Tooltip("Player counts as 'directly below' if within this horizontal distance")]
    public float directlyBelowRange = 1.2f;
    
    [Tooltip("Extra gravity multiplier on top of the above if the player is directly below (1 = none)")]
    public float directlyBelowGravityBonus = 1.3f;

    [Header("Slam In Place (wave attack)")]
    public float slamJumpHeight = 5f;
    
    [Tooltip("Seconds the boss hangs at the top before slamming down")]
    public float slamHangTime = 0.25f;
    public float slamFallGravity = 4f;

    [Header("Wall Bounce (all jumps)")]
    [Tooltip("In the air, bounce off walls and closed entrances instead of sticking to them")]
    public bool bounceOffWalls = true;
    
    [Tooltip("1 = keep full horizontal speed after the bounce, 0.8 = lose 20%")]
    [Range(0f, 1.5f)]
    public float wallBounceKeep = 1f;

    [Header("Charge Attack")]
    [Tooltip("Pause before the charge starts (the player's warning)")]
    public float chargeWindup = 0.8f;
    public Color windupColor = new Color(1f, 0.55f, 0.55f);
    public float chargeStartSpeed = 3f;
    public float chargeMaxSpeed = 16f;
    
    [Tooltip("Units/second gained every second")]
    public float chargeAcceleration = 12f;
    
    [Tooltip("Safety timeout in case no wall is ever hit")]
    public float chargeMaxTime = 6f;
    
    [Tooltip("Seconds the boss is stunned after crashing into the wall")]
    public float chargeRecoverTime = 1f;
    
    [Tooltip("Small bounce back off the wall (X is away from the wall). Set to 0,0 to disable.")]
    public Vector2 crashBounce = new Vector2(2f, 3f);

    public bool FacingRight { get; private set; } = true;
    public Bounds Bounds { get { return col.bounds; } }

    private Rigidbody2D rb;
    private Collider2D col;
    private SpriteRenderer sr;
    private float baseGravity;
    private Color originalColor = Color.white;
    private readonly RaycastHit2D[] wallHits = new RaycastHit2D[4];

    // NOTE: If you get an obsolete warning, swap rb.velocity for rb.linearVelocity here only.
    private Vector2 Velocity
    {
        get { return rb.linearVelocity; }
        set { rb.linearVelocity = value; }
    }

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        col = GetComponent<Collider2D>();
        sr = GetComponentInChildren<SpriteRenderer>();
        baseGravity = rb.gravityScale;
        if (sr != null) originalColor = sr.color;
        if (player == null)
        {
            GameObject p = GameObject.FindGameObjectWithTag("Player");
            if (p != null) player = p.transform;
        }
    }

   
    // Public actions (run these with "yield return" from BossAttack)
   

    // One normal hop toward the player.
    public IEnumerator Hop()
    {
        yield return JumpRoutine(hopHeight, hopSpeed, false, 1f, 1f, 0f);
    }

    // Higher jump that follows the player, then falls with stronger gravity.
    public IEnumerator HighJump()
    {
        yield return JumpRoutine(highJumpHeight, highJumpSpeed, true,
                                 highJumpFallGravity, directlyBelowGravityBonus, 0f);
    }

    // Jump Straight up, hang, then slam down. BossAttack spawns the waves after this finishes.
    public IEnumerator SlamInPlace()
    {
        yield return JumpRoutine(slamJumpHeight, 0f, false, slamFallGravity, 1f, slamHangTime);
    }

    // Windup pause -> accelerating horizontal run -> crash into wall -> recover.
    public IEnumerator Charge()
    {
        float dir = DirectionToPlayer();
        Face(dir);

        // Windup: stand still and tint color so the player can read it
        Velocity = new Vector2(0f, Velocity.y);
        if (sr != null) sr.color = windupColor;
        yield return new WaitForSeconds(chargeWindup);
        if (sr != null) sr.color = originalColor;

        float speed = chargeStartSpeed;
        float timer = 0f;
        while (timer < chargeMaxTime)
        {
            speed = Mathf.MoveTowards(speed, chargeMaxSpeed, chargeAcceleration * Time.fixedDeltaTime);
            Velocity = new Vector2(dir * speed, Velocity.y);
            yield return new WaitForFixedUpdate();
            timer += Time.fixedDeltaTime;
            if (HitWall(dir)) break;
        }

        // Crash
        Velocity = new Vector2(-dir * crashBounce.x, crashBounce.y);
        yield return new WaitForSeconds(0.1f);
        while (!IsGrounded()) yield return new WaitForFixedUpdate();
        Velocity = new Vector2(0f, Velocity.y);
        yield return new WaitForSeconds(chargeRecoverTime);
    }

    // Called when the boss dies or gets interrupted.
    public void StopAndReset()
    {
        rb.gravityScale = baseGravity;
        Velocity = Vector2.zero;
        if (sr != null) sr.color = originalColor;
    }

    public bool IsGrounded()
    {
        Bounds b = col.bounds;
        Vector2 center = new Vector2(b.center.x, b.min.y - 0.03f);
        Vector2 size = new Vector2(b.size.x * 0.9f, 0.06f);
        return Physics2D.OverlapBox(center, size, 0f, groundMask) != null;
    }

    
    // One routine for every jump so they all share the same physics.
    // height       - how high the jump goes (adjustable in the Inspector)
    // speed        - horizontal speed (0 = straight up and down)
    // track        - follow the player's side while rising
    // fallGravity  - gravity multiplier on the way down
    // belowBonus   - extra gravity multiplier if the player is directly below
    // apexHang     - seconds to float at the top before falling
    private IEnumerator JumpRoutine(float height, float speed, bool track,
                                    float fallGravity, float belowBonus, float apexHang)
    {
        // v = sqrt(2 * g * h) gives exactly the launch speed needed to reach "height"
        float g = Mathf.Abs(Physics2D.gravity.y) * baseGravity;
        float xVel = 0f;

        if (speed != 0f)
        {
            float dir = DirectionToPlayer();
            Face(dir);
            xVel = dir * speed;
        }

        rb.gravityScale = baseGravity;
        Velocity = new Vector2(xVel, Mathf.Sqrt(2f * g * height));
        bool hung = false;
        bool bounced = false;   // after a wall bounce the boss stops steering toward the player
        yield return new WaitForFixedUpdate();

        while (true)
        {
            if (Velocity.y > 0.05f){

                // Rising: normal gravity, optionally steer toward the player
                rb.gravityScale = baseGravity;
                if (track && !bounced && speed != 0f){

                    float dir = DirectionToPlayer();
                    Face(dir);
                    xVel = dir * speed;
                }
            }
            else{

                // At the top: optional hang time
                if (!hung && apexHang > 0f){

                    hung = true;
                    rb.gravityScale = 0f;
                    Velocity = Vector2.zero;
                    yield return new WaitForSeconds(apexHang);
                    continue;
                }

                // Falling: stronger gravity (even stronger if the player is below)
                float mult = fallGravity;
                if (PlayerDirectlyBelow()) mult *= belowBonus;
                rb.gravityScale = baseGravity * mult;

                if (IsGrounded()) break;
            }

            // Wall bounce: look one physics step ahead in the direction of travel.
            // If a wall is there, flip the horizontal velocity and keep the speed.
            if (bounceOffWalls && Mathf.Abs(xVel) > 0.01f){

                float lookAhead = Mathf.Abs(xVel) * Time.fixedDeltaTime + 0.05f;
                if (HitWall(Mathf.Sign(xVel), lookAhead)){

                    xVel = -xVel * wallBounceKeep;
                    bounced = true;
                    Face(Mathf.Sign(xVel));
                }
            }

            Velocity = new Vector2(xVel, Velocity.y);
            yield return new WaitForFixedUpdate();
        }

        rb.gravityScale = baseGravity;
        Velocity = new Vector2(0f, Velocity.y);
    }

    private bool PlayerDirectlyBelow() {

        if (player == null) return false;
        return player.position.y < transform.position.y &&
               Mathf.Abs(player.position.x - transform.position.x) <= directlyBelowRange;
    }

    // Looks just ahead of the boss for a wall. The normal check means the
    // floor under the boss is never mistaken for a wall.
    private bool HitWall(float dir, float distance = 0.05f){

        ContactFilter2D filter = new ContactFilter2D();
        filter.SetLayerMask(wallMask);
        filter.useTriggers = false;

        int count = col.Cast(new Vector2(dir, 0f), filter, wallHits, distance);
        for (int i = 0; i < count; i++){

            if (wallHits[i].normal.x * dir < -0.5f) return true;
        }
        return false;
    }

    private float DirectionToPlayer() {

        if (player == null) return FacingRight ? 1f : -1f;
        float diff = player.position.x - transform.position.x;
        if (Mathf.Abs(diff) < 0.01f) return FacingRight ? 1f : -1f;
        return Mathf.Sign(diff);
    }

    private void Face(float dir) {

        FacingRight = dir > 0f;
        if (sr != null) sr.flipX = spriteFacesRight ? !FacingRight : FacingRight;
    }
}
