/***************************************************************
*file: SlimeDamage.cs
*author: Joel Rojo and Craig Takahashi
*class: CS 4700 – Game Development
*assignment: Final Program
*date last modified: 12/5/2026
*
*purpose: This script lets a slime deal damage while it touches the
*player: half a heart every attackCooldown seconds.
*
****************************************************************/
using UnityEngine;

public class SlimeDamage : MonoBehaviour
{
    [SerializeField] private float attackCooldown = 1f;

    private float nextAttackTime;

    //function: Awake
    //purpose: Unity calls this first; sets the starting values
    private void Awake()
    {
        nextAttackTime = 0f;
    }

    //function: OnCollisionStay2D
    //purpose: Unity calls this every physics step while touching something.
    //Stay (not Enter) = keeps hurting every attackCooldown seconds while touching
    private void OnCollisionStay2D(Collision2D collision)
    {
        // Find the player
        PlayerMovement player =
            collision.gameObject.GetComponentInParent<PlayerMovement>();

        if (player == null)
            return;

        // Dead slimes don't hurt
        SlimeHealth slime = GetComponentInParent<SlimeHealth>();

        if (slime == null || slime.getHealth() <= 0)
            return;

        // Prevent repeated damage too quickly
        if (Time.time < nextAttackTime)
            return;

        // Find player damage script
        PlayerHealth playerHealth =
            player.GetComponent<PlayerHealth>();

        if (playerHealth == null)
        {
            playerHealth =
                player.GetComponentInParent<PlayerHealth>();
        }

        if (playerHealth == null)
            return;

        // Damage player by half a heart
        // (pass our position so the player gets knocked away from us)
        playerHealth.hitByEnemy(transform.position);

        nextAttackTime = Time.time + attackCooldown;

        print("Slime attacked player! Player lost half a heart.");
    }
}
