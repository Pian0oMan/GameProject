/***************************************************************
*file: PlayerHealth.cs
*author: Joel Rojo and Craig Takahashi
*class: CS 4700 – Game Development
*assignment: Final Program
*date last modified: 12/5/2026
*
*purpose: This script allows the player character to take damage. When
*hit, the player is knocked back away from the enemy and flashes white
*during a short invincibility window. hitByEnemy takes an optional damage
*amount so the boss can hit harder than a slime (default 1 = half a heart).
*At 0 health the DeathScene is loaded.
*
****************************************************************/
using System.Collections;
using UnityEngine;

public class PlayerHealth : MonoBehaviour
{
    private const string FLASH_PROPERTY = "_FlashAmount";
    private const string DEATH_SCENE = "DeathScene";

    [SerializeField] private int maxHealth = 10;

    [Header("Getting Hit")]
    [Tooltip("Seconds the player can't be hurt again after a hit")]
    [SerializeField] private float invincibilityTime = 1f;
    [Tooltip("Seconds between white flashes while invincible")]
    [SerializeField] private float flashInterval = 0.1f;
    [Tooltip("X = push away from the enemy, Y = pop upward")]
    [SerializeField] private Vector2 knockbackForce = new Vector2(4f, 2f);
    [Tooltip("Seconds the player loses control while being knocked back")]
    [SerializeField] private float knockbackTime = 0.2f;

    private int currentHealth;
    private bool invincible;
    private SpriteRenderer sr;
    private PlayerMovement movement;

    //function: Awake
    //purpose: Unity calls this first; sets full health and starting values
    private void Awake()
    {
        currentHealth = maxHealth;
        invincible = false;
    }

    //function: Start
    //purpose: finds the sprite renderer and movement script on the player
    private void Start()
    {
        sr = GetComponent<SpriteRenderer>();
        movement = GetComponent<PlayerMovement>();
        print("Player Health: 5 Hearts");
    }

    //function: getCurrentHealth
    //purpose: returns the player's current health (2 = one full heart)
    public int getCurrentHealth()
    {
        return currentHealth;
    }

    //function: hitByEnemy
    //purpose: removes health and knocks the player away from enemyPosition.
    //damage = how much health to remove (1 = half a heart, the default)
    public void hitByEnemy(Vector2 enemyPosition, int damage = 1)
    {
        // Ignore hits during invincibility frames (or if already dead)
        if (invincible || currentHealth <= 0)
            return;

        currentHealth -= damage;
        currentHealth = Mathf.Clamp(currentHealth, 0, maxHealth);
        print("Player Health: " + currentHealth);

        if (currentHealth <= 0)
        {
            die();
            return;
        }

        // Enemy on our right -> fly left (-1). Enemy on our left -> fly right (+1).
        float direction = (transform.position.x < enemyPosition.x) ? -1f : 1f;
        if (movement != null)
        {
            movement.knockback(new Vector2(knockbackForce.x * direction, knockbackForce.y), knockbackTime);
        }

        StartCoroutine(invincibilityFlash());
    }

    //function: invincibilityFlash
    //purpose: makes the player invincible and flashes them white on and off
    //for invincibilityTime seconds (a coroutine runs over several frames)
    private IEnumerator invincibilityFlash()
    {
        invincible = true;

        float timer = 0f;
        bool white = false;
        while (timer < invincibilityTime)
        {
            white = !white;
            setFlash(white ? 1f : 0f);
            yield return new WaitForSeconds(flashInterval);
            timer += flashInterval;
        }

        setFlash(0f);
        invincible = false;
    }

    //function: setFlash
    //purpose: sets how white the player is (0 = normal, 1 = white).
    //Needs the SpriteFlash material on the player's Sprite Renderer
    private void setFlash(float amount)
    {
        if (sr != null && sr.material.HasProperty(FLASH_PROPERTY))
        {
            sr.material.SetFloat(FLASH_PROPERTY, amount);
        }
    }

    //function: die
    //purpose: loads the death scene
    private void die()
    {
        print("Player has died!");
        UnityEngine.SceneManagement.SceneManager.LoadScene(DEATH_SCENE);
    }
}
