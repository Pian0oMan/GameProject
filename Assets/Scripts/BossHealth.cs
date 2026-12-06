/***************************************************************
*file: BossHealth.cs
*author: Craig Takahashi
*class: CS 4700 – Game Development
*assignment: Final Program
*date last modified: 12/5/2026
*
*purpose: This script is the King Slime boss's health. It takes damage
*from the player's slash, flashes white when hit, reaches phase 2 at half
*health, and dies at 0 HP. Use the onPhaseTwo / onDeath events in the
*Inspector to hook up things like opening the boss-room doors, a roar
*sound, or a victory scene (BossAttack listens to onDeath).
*
****************************************************************/
using System.Collections;
using UnityEngine;
using UnityEngine.Events;

public class BossHealth : MonoBehaviour
{
    private const string FLASH_PROPERTY = "_FlashAmount";

    [SerializeField] private int maxHealth = 10;

    [Header("Phases")]
    [Range(0.1f, 0.9f)]
    [Tooltip("Phase 2 starts when health drops to this fraction of max")]
    [SerializeField] private float phaseTwoThreshold = 0.5f;

    [Header("Getting Hit")]
    [SerializeField] private float flashTime = 0.1f;
    [Tooltip("Ignores repeat hits inside this window (stops one slash hitting twice if the boss has several colliders)")]
    [SerializeField] private float minTimeBetweenHits = 0.05f;

    [Header("Death")]
    [Tooltip("Seconds before the defeated boss disappears")]
    [SerializeField] private float destroyDelay = 0.1f;

    // Public so other scripts (and the Inspector) can listen for these
    [Header("Events")]
    public UnityEvent onPhaseTwo;
    public UnityEvent onDeath;

    private int currentHealth;
    private bool dead;
    private bool phaseTwo;
    private SpriteRenderer sr;
    private Color originalColor;
    private float lastHitTime;
    private Coroutine flashRoutine;

    //function: Awake
    //purpose: Unity calls this first; sets full health and starting values
    private void Awake()
    {
        currentHealth = maxHealth;
        dead = false;
        phaseTwo = false;
        lastHitTime = -999f;
        originalColor = Color.white;

        sr = GetComponentInChildren<SpriteRenderer>();
        if (sr != null) originalColor = sr.color;
    }

    //function: isDead
    //purpose: returns true once the boss has died
    public bool isDead()
    {
        return dead;
    }

    //function: inPhaseTwo
    //purpose: returns true once the boss is at or below half health
    public bool inPhaseTwo()
    {
        return phaseTwo;
    }

    //function: getCurrentHealth
    //purpose: returns the boss's current health
    public int getCurrentHealth()
    {
        return currentHealth;
    }

    //function: takeHit
    //purpose: called by PlayerAttack when the slash hitbox overlaps the boss;
    //removes health, starts phase 2 at half health, and flashes the boss
    public void takeHit(int damage)
    {
        if (dead) return;

        if (Time.time - lastHitTime < minTimeBetweenHits) return;
        lastHitTime = Time.time;

        currentHealth = Mathf.Clamp(currentHealth - damage, 0, maxHealth);
        print("Boss Health: " + currentHealth);

        if (currentHealth <= 0)
        {
            die();
            return;
        }

        if (!phaseTwo && currentHealth <= maxHealth * phaseTwoThreshold)
        {
            phaseTwo = true;
            print("Boss entered phase 2!");
            onPhaseTwo.Invoke();
        }

        if (flashRoutine != null) StopCoroutine(flashRoutine);

        flashRoutine = StartCoroutine(hitFlash());
    }

    //function: hitFlash
    //purpose: turns the boss white for flashTime seconds
    private IEnumerator hitFlash()
    {
        setFlash(1f);
        yield return new WaitForSeconds(flashTime);
        setFlash(0f);
    }

    //function: setFlash
    //purpose: uses the same SpriteFlash material as the player (_FlashAmount).
    //If the boss doesn't have that material it tints the sprite red instead
    private void setFlash(float amount)
    {
        if (sr == null) return;
        if (sr.material.HasProperty(FLASH_PROPERTY)) sr.material.SetFloat(FLASH_PROPERTY, amount);
        else sr.color = Color.Lerp(originalColor, Color.red, amount);
    }

    //function: die
    //purpose: marks the boss dead, tells listeners, and removes it after a delay
    private void die()
    {
        dead = true;
        print("Boss has died!");

        setFlash(0f);
        onDeath.Invoke();   // BossAttack listens to this to stop its AI
        Destroy(gameObject, destroyDelay);
    }
}
