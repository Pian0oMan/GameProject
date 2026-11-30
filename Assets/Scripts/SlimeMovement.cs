/**************************************
 * file slimeMovement.cs
 * author Joel Rojo and Craig Takahashi
 * class 4700 Game Development
 * Final Program
 * Purpose: This script allows the slime to patrol a set area 
 * 
 * **************************************/

// using System.Numerics;
using UnityEngine;

public class SlimeMovement : MonoBehaviour
{
    [Header("Patrol Settings")]
    public float patrolDistance = 1f;
    public float speed = 1.7f;

    [Tooltip("Use (1,0,0) for left/right or (0,1,0) for up/down.")]
    public Vector3 patrolAxis = Vector3.right;

    private Vector3 startPosition;
    private Vector3 targetPosition;
    private bool movingForward = true;
    private float knockbackTimer = 0f;

    private Rigidbody2D rb;
    
    public void Knockback(Vector2 velocity, float duration)
    {
        rb.linearVelocity = velocity;
        knockbackTimer = duration;
    }

    private void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        startPosition = transform.position;

        patrolAxis = patrolAxis.normalized;

        SetTarget();
    }
    private void Update(){
        if (knockbackTimer > 0f)
        {
            knockbackTimer -= Time.deltaTime;
            if (knockbackTimer <= 0f)
            {
                rb.linearVelocity = new Vector2(0f, rb.linearVelocityY);
            }
            return;
        }
        if (player != null){
            // Start chasing when the player comes within Detection Range
            if (!chasing && CanSeePlayer()){
                chasing = true;
            }
            // Keep chasing until the player gets farther than Chase Range
            if (chasing){
                float distance = Vector2.Distance(transform.position, player.position);

                if (distance > chaseRange){
                    chasing = false;
                }
                else{
                    Vector3 chaseTarget = new Vector3(player.position.x, transform.position.y,
                                                        transform.position.z);

                    transform.position = Vector3.MoveTowards(transform.position,
                                          chaseTarget,chaseSpeed * Time.deltaTime);
                    return;
                }
            }
        }

        // Normal patrol movement
                Vector3 patrolTarget = new Vector3(targetPosition.x, transform.position.y,
                                            transform.position.z);
        transform.position = Vector3.MoveTowards(transform.position, patrolTarget,
                                                    speed * Time.deltaTime);

        if (Mathf.Abs(transform.position.x - targetPosition.x) < 0.01f){
            movingForward = !movingForward;
            SetTarget();
        }

    }

    private void SetTarget(){
        targetPosition = startPosition + patrolAxis * 
                             patrolDistance * (movingForward ? 1f : -1f);
    }
    //Part of Script that allows slime to detect player nearby in line of sight
    [Header("Player Detection")]

    public Transform player;
    public float detectionRange = 3f;
    public float chaseRange = 4.3f;
    public float chaseSpeed = 2.2f;
    public LayerMask obstacleLayer;
    private bool chasing = false;

    private bool CanSeePlayer(){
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

    public float GetDirection()
    {
        Vector2 direction = (player.position - transform.position).normalized;
        return direction.x;
    }
}
