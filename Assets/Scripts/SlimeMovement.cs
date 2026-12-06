/***************************************************************
*file: SlimeMovement.cs
*author: Joel Rojo and Craig Takahashi
*class: CS 4700 – Game Development
*assignment: Final Program
*date last modified: 12/5/2026
*
*purpose: This script lets the slime patrol a set area, chase the player
*when it sees them within detectionRange (until they get farther than
*chaseRange), and be knocked back when hit.
*
****************************************************************/
using UnityEngine;

public class SlimeMovement : MonoBehaviour
{
    private const float ARRIVE_DISTANCE = 0.01f;

    [Header("Patrol Settings")]
    [SerializeField] private float patrolDistance = 1f;
    [SerializeField] private float speed = 1.7f;
    [Tooltip("Use (1,0,0) for left/right or (0,1,0) for up/down.")]
    [SerializeField] private Vector3 patrolAxis = Vector3.right;

    [Header("Player Detection")]
    [Tooltip("Leave empty to find the Player automatically")]
    [SerializeField] private Transform player;
    [SerializeField] private float detectionRange = 3f;
    [SerializeField] private float chaseRange = 4.3f;
    [SerializeField] private float chaseSpeed = 2.2f;
    [SerializeField] private LayerMask obstacleLayer;

    private Vector3 startPosition;
    private Vector3 targetPosition;
    private bool movingForward;
    private bool chasing;
    private float knockbackTimer;
    private Rigidbody2D rb;

    //function: Awake
    //purpose: Unity calls this first; sets the starting values
    private void Awake()
    {
        movingForward = true;
        chasing = false;
        knockbackTimer = 0f;
    }

    //function: Start
    //purpose: remembers where the slime started, finds the player if the slot
    //is empty (e.g. slime dragged in from the prefab), and sets the first target
    private void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        startPosition = transform.position;

        if (player == null)
        {
            PlayerMovement p = FindFirstObjectByType<PlayerMovement>();
            if (p != null) player = p.transform;
        }

        patrolAxis = patrolAxis.normalized;

        setTarget();
    }

    //function: Update
    //purpose: every frame: wait out knockback, chase the player if they're
    //seen, otherwise patrol back and forth
    private void Update()
    {
        if (knockbackTimer > 0f)
        {
            knockbackTimer -= Time.deltaTime;
            if (knockbackTimer <= 0f)
            {
                rb.linearVelocity = new Vector2(0f, rb.linearVelocityY);
            }
            return;
        }

        if (player != null)
        {
            // Start chasing when the player comes within Detection Range
            if (!chasing && canSeePlayer())
            {
                chasing = true;
            }
            // Keep chasing until the player gets farther than Chase Range
            if (chasing)
            {
                float distance = Vector2.Distance(transform.position, player.position);

                if (distance > chaseRange)
                {
                    chasing = false;
                }
                else
                {
                    Vector3 chaseTarget = new Vector3(player.position.x, transform.position.y,
                                                      transform.position.z);

                    transform.position = Vector3.MoveTowards(transform.position,
                                                             chaseTarget, chaseSpeed * Time.deltaTime);
                    return;
                }
            }
        }

        // Normal patrol movement (left/right only - gravity handles up/down)
        Vector3 patrolTarget = new Vector3(targetPosition.x, transform.position.y,
                                           transform.position.z);
        transform.position = Vector3.MoveTowards(transform.position, patrolTarget,
                                                 speed * Time.deltaTime);

        if (Mathf.Abs(transform.position.x - targetPosition.x) < ARRIVE_DISTANCE)
        {
            movingForward = !movingForward;
            setTarget();
        }
    }

    //function: knockback
    //purpose: called by PlayerAttack when hit; launches the slime with the
    //given velocity and pauses its movement for duration seconds
    public void knockback(Vector2 velocity, float duration)
    {
        rb.linearVelocity = velocity;
        knockbackTimer = duration;
    }

    //function: getDirection
    //purpose: returns the left/right direction toward the player
    //(positive = player is to the right, 0 if there is no player)
    public float getDirection()
    {
        if (player == null) return 0f;
        Vector2 direction = (player.position - transform.position).normalized;
        return direction.x;
    }

    //function: setTarget
    //purpose: sets the patrol target to one end of the patrol area
    private void setTarget()
    {
        targetPosition = startPosition + patrolAxis *
                         patrolDistance * (movingForward ? 1f : -1f);
    }

    //function: canSeePlayer
    //purpose: returns true if the player is within detectionRange and no
    //obstacle is blocking the line of sight
    private bool canSeePlayer()
    {
        if (player == null)
            return false;

        Vector2 direction = (player.position - transform.position).normalized;

        float distance = Vector2.Distance(transform.position, player.position);

        if (distance > detectionRange)
            return false;

        RaycastHit2D hit = Physics2D.Raycast(transform.position, direction,
                                             distance, obstacleLayer);
        return hit.collider == null;
    }
}
