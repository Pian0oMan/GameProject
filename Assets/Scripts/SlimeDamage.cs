/**************************************
 * file slimeDamage.cs
 * author Joel Rojo and Craig Takahashi
 * class 4700 Game Development
 * Final Program
 * Purpose: This script allows the slime deal damage when 
 * colliding with the player
 * 
 * **************************************/
using UnityEngine;

public class SlimeDamage : MonoBehaviour
{
    public float attackCooldown = 1f;

    private float nextAttackTime;

    // 2D games need the "2D" versions of collision functions.
    // Stay (not Enter) = keeps hurting every attackCooldown seconds while touching.
    private void OnCollisionStay2D(Collision2D collision)
    {
        // Find the player
        PlayerMovement player =
            collision.gameObject.GetComponentInParent<PlayerMovement>();

        if (player == null)
            return;

        // Find slime health
        SlimeHealth slime = GetComponentInParent<SlimeHealth>();

        if (slime == null || slime.health <= 0)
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
        playerHealth.HitByEnemy(transform.position);

        nextAttackTime = Time.time + attackCooldown;

        print("Slime attacked player! Player lost half a heart.");
    }
}