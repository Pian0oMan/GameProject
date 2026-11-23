/**************************************
 * file slimeMovement.cs
 * author Joel Rojo and Craig Takahashi
 * class 4700 Game Development
 * Final Program
 * Purpose: This script allows the slime to patrol a set area 
 * 
 * **************************************/

using UnityEngine;

public class SlimeMovement : MonoBehaviour
{
    [Header("Patrol Settings")]
    public float patrolDistance = 3f;
    public float speed = 2f;

    [Tooltip("Use (1,0,0) for left/right or (0,1,0) for up/down.")]
    public Vector3 patrolAxis = Vector3.right;

    private Vector3 startPosition;
    private Vector3 targetPosition;
    private bool movingForward = true;

    private void Start()
    {
        startPosition = transform.position;
        patrolAxis = patrolAxis.normalized;

        SetTarget();
    }
    private void Update(){
        if (player != null){
            if (!chasing && CanSeePlayer()){
                chasing = true;
            }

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
        transform.position = Vector3.MoveTowards(transform.position, targetPosition,
                                                    speed * Time.deltaTime);

        if (Vector3.Distance(transform.position, targetPosition) < 0.01f){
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
    public float detectionRange = 5f;
    public float chaseRange = 8f;
    public float chaseSpeed = 4f;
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
}
