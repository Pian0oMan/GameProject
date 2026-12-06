/**************************************
 * file BossHealth.cs
 * author Craig Takahashi
 * class 4700 Game Development
 * Final Program
 * Purpose: this script is for Boss's health. Takes damage from the player's slash, 
 * flashes white when hit, switches to phase 2 at half health, and dies at no HP.
 *
 * Use the onPhaseTwo / onDeath events in the Inspector to hook up
 * things like opening the boss-room doors, a roar sound, or a victory scene.
 **************************************/
using System.Collections;
using UnityEngine;
using UnityEngine.Events;

public class BossHealth : MonoBehaviour
{
    public int maxHealth = 30;
    public int currentHealth;

    [Header("Phases")]
    [Range(0.1f, 0.9f)]
    
    [Tooltip("Phase 2 starts when health drops to this fraction of max")]
    public float phaseTwoThreshold = 0.5f;

    [Header("Getting Hit")]
    public float flashTime = 0.1f;
    
    [Tooltip("Ignores repeat hits inside this window (stops one slash hitting twice if the boss has several colliders)")]
    public float minTimeBetweenHits = 0.05f;

    [Header("Death")]
    public float destroyDelay = 2f;

    [Header("Events")]
    public UnityEvent onPhaseTwo;
    public UnityEvent onDeath;

    public bool IsDead { get; private set; }
    public bool InPhaseTwo { get; private set; }

    private SpriteRenderer sr;
    private Color originalColor = Color.white;
    private float lastHitTime = -999f;
    private Coroutine flashRoutine;

    private void Awake() {

        currentHealth = maxHealth;
        sr = GetComponentInChildren<SpriteRenderer>();
        if (sr != null) originalColor = sr.color;
    }

    // Called by PlayerAttack when the slash hitbox overlaps the boss
    public void TakeHit(int damage) {

        if (IsDead) return;

        if (Time.time - lastHitTime < minTimeBetweenHits) return;
        lastHitTime = Time.time;

        currentHealth = Mathf.Clamp(currentHealth - damage, 0, maxHealth);
        print("Boss Health: " + currentHealth);

        if (currentHealth <= 0) {

            Die();
            return;
        }

        if (!InPhaseTwo && currentHealth <= maxHealth * phaseTwoThreshold) {

            InPhaseTwo = true;
            print("Boss entered phase 2!");
            onPhaseTwo.Invoke();
        }

        if (flashRoutine != null) StopCoroutine(flashRoutine);

        flashRoutine = StartCoroutine(HitFlash());
    }

    private IEnumerator HitFlash() {

        SetFlash(1f);
        yield return new WaitForSeconds(flashTime);
        SetFlash(0f);

    }

    // Uses the same SpriteFlash material as the player (_FlashAmount).
    // If the boss doesn't have that material it tints the sprite red instead.
    private void SetFlash(float amount) {

        if (sr == null) return;
        if (sr.material.HasProperty("_FlashAmount")) sr.material.SetFloat("_FlashAmount", amount);

        else sr.color = Color.Lerp(originalColor, Color.red, amount);
    }

    private void Die() {

        IsDead = true;
        print("Boss has died!");

        SetFlash(0f);
        onDeath.Invoke();   // BossAttack listens to this to stop its AI
        Destroy(gameObject, destroyDelay);

    }
}
