/**************************************
 * file PlayerHealth.cs
 * author Joel Rojo and Craig Takahashi
 * class 4700 Game Development
 * Final Program
 * Purpose: This script allows the player character to take damage.
 * When hit, the player is knocked back away from the enemy and
 * flashes white during a short invincibility window.
 *
 * CHANGE: HitByEnemy now takes an optional damage amount so the boss can
 * hit harder than a slime. Existing calls like HitByEnemy(position)
 * still work and deal 1 damage.
 *
 * **************************************/
using System.Collections;
using UnityEngine;

public class PlayerHealth : MonoBehaviour
{
    public int maxHealth = 10;
    public int currentHealth;

    [Header("Getting Hit")]
    [Tooltip("Seconds the player can't be hurt again after a hit")]
    public float invincibilityTime = 1f;
    [Tooltip("Seconds between white flashes while invincible")]
    public float flashInterval = 0.1f;
    [Tooltip("X = push away from the enemy, Y = pop upward")]
    public Vector2 knockbackForce = new Vector2(4f, 2f);
    [Tooltip("Seconds the player loses control while being knocked back")]
    public float knockbackTime = 0.2f;

    private bool invincible = false;
    private SpriteRenderer sr;
    private PlayerMovement movement;

    private void Start(){
        currentHealth = maxHealth;
        sr = GetComponent<SpriteRenderer>();
        movement = GetComponent<PlayerMovement>();
        print("Player Health: 5 Hearts");
    }

    // enemyPosition = where the hit came from, so we know which way to get knocked
    // damage        = how much health to remove (1 = half a heart). Defaults to 1.
    public void HitByEnemy(Vector2 enemyPosition, int damage = 1){
        // Ignore hits during invincibility frames (or if already dead)
        if (invincible || currentHealth <= 0)
            return;

        currentHealth -= damage;
        currentHealth = Mathf.Clamp(currentHealth, 0, maxHealth);
        print("Player Health: " + currentHealth);

        if (currentHealth <= 0){
            Die();
            return;
        }

        // Enemy on our right -> fly left (-1). Enemy on our left -> fly right (+1).
        float direction = (transform.position.x < enemyPosition.x) ? -1f : 1f;
        if (movement != null){
            movement.Knockback(new Vector2(knockbackForce.x * direction, knockbackForce.y), knockbackTime);
        }

        StartCoroutine(InvincibilityFlash());
    }

    // A coroutine can pause with "yield return" and continue later,
    // so this runs over several frames instead of all at once.
    private IEnumerator InvincibilityFlash(){
        invincible = true;

        float timer = 0f;
        bool white = false;
        while (timer < invincibilityTime){
            white = !white;
            SetFlash(white ? 1f : 0f);
            yield return new WaitForSeconds(flashInterval);
            timer += flashInterval;
        }

        SetFlash(0f);
        invincible = false;
    }

    // Needs the SpriteFlash material on the player's Sprite Renderer
    private void SetFlash(float amount){
        if (sr != null && sr.material.HasProperty("_FlashAmount")){
            sr.material.SetFloat("_FlashAmount", amount);
        }
    }

    private void Die(){
        print("Player has died!");
        UnityEngine.SceneManagement.SceneManager.LoadScene("DeathScene");
    }
}
