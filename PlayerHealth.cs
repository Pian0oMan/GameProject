/**************************************
 * file PlayerHealth.cs
 * Purpose: Player health, damage, invincibility, death, and respawn.
 **************************************/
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
    private bool isDead = false;
    private SpriteRenderer sr;
    private PlayerMovement movement;

    public bool IsDead => isDead;

    private void Start()
    {
        currentHealth = maxHealth;
        sr = GetComponent<SpriteRenderer>();
        movement = GetComponent<PlayerMovement>();
        print("Player Health: " + currentHealth);
    }

    public void HitByEnemy(Vector2 enemyPosition)
    {
        // Ignore hits during invincibility frames or after death.
        if (invincible || isDead || currentHealth <= 0)
            return;

        // Remove half a heart (one health point).
        currentHealth = Mathf.Clamp(currentHealth - 1, 0, maxHealth);
        print("Player Health: " + currentHealth);

        if (currentHealth <= 0)
        {
            Die();
            return;
        }

        // Enemy on our right -> fly left. Enemy on our left -> fly right.
        float direction = (transform.position.x < enemyPosition.x) ? -1f : 1f;

        if (movement != null)
        {
            movement.Knockback(
                new Vector2(knockbackForce.x * direction, knockbackForce.y),
                knockbackTime
            );
        }

        StartCoroutine(InvincibilityFlash());
    }

    private IEnumerator InvincibilityFlash()
    {
        invincible = true;

        float timer = 0f;
        bool white = false;

        while (timer < invincibilityTime && !isDead)
        {
            white = !white;
            SetFlash(white ? 1f : 0f);

            yield return new WaitForSeconds(flashInterval);
            timer += flashInterval;
        }

        SetFlash(0f);
        invincible = false;
    }

    private void SetFlash(float amount)
    {
        if (sr != null && sr.material.HasProperty("_FlashAmount"))
        {
            sr.material.SetFloat("_FlashAmount", amount);
        }
    }

    private void Die()
    {
        if (isDead)
            return;

        isDead = true;
        invincible = false;
        StopAllCoroutines();
        SetFlash(0f);

        if (movement != null)
            movement.SetControlsEnabled(false);

        print("Player has died!");

        if (GameManager.Instance != null)
            GameManager.Instance.GameOver();
        else
            Debug.LogWarning("No GameManager found. Game Over menu cannot open.");
    }

    // Called by GameManager after moving the player to the last checkpoint.
    public void Respawn()
    {
        StopAllCoroutines();

        currentHealth = maxHealth;
        isDead = false;
        invincible = false;
        SetFlash(0f);

        if (movement != null)
            movement.SetControlsEnabled(true);

        print("Player respawned. Health: " + currentHealth);
    }
}
