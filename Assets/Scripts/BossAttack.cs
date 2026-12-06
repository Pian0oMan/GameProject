/**************************************
 * file BossAttack.cs
 * author Craig Takahashi
 * class 4700 Game Development
 * Final Program
 * Purpose: this script is for the boss's "brain". It hops toward the player a few times,
 * then picks an attack:
 *   - High Jump
 *   - Charge
 *   - Wave Slam (phase 2 only, after the boss drops to half health)
 * It also damages the player on touch and runs the wave projectiles.
 *
 * Needs BossMovement and BossHealth on the same GameObject.
 **************************************/
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BossAttack : MonoBehaviour
{
    private enum AttackType { HighJump = 0, Charge = 1, WaveSlam = 2 }

    [Header("AI")]
    [Tooltip("Boss wakes up when the player is this close. 0 = active immediately.")]
    public float activationRange = 12f;
    public int hopsBeforeAttackMin = 2;
    public int hopsBeforeAttackMax = 4;
    public float pauseBetweenHops = 0.5f;
    public float pauseAfterAttack = 0.8f;
    
    [Tooltip("Pauses are multiplied by this in phase 2 (smaller = more aggressive)")]
    public float phaseTwoPauseMultiplier = 0.7f;

    [Header("Attack Weights (higher = more likely)")]
    public float highJumpWeight = 1f;
    public float chargeWeight = 1f;
    
    [Tooltip("Only used in phase 2")]
    public float waveSlamWeight = 1.2f;

    [Header("Windups")]
    [Tooltip("Crouch pause before the high jump and the wave slam")]
    public float jumpAttackWindup = 0.4f;
    public float waveRecoverTime = 0.8f;

    [Header("Touch Damage")]
    public bool damageOnTouch = true;
    
    [Tooltip("Player HP removed when the boss touches them (player has 10 HP by default)")]
    public int touchDamage = 1;

    [Header("Wave (phase 2)")]
    [Tooltip("A prefab with just a SpriteRenderer (no script needed). Make it low to the ground so the player can jump over it.")]
    public GameObject wavePrefab;
    public float waveSpeed = 7f;
    public float waveLifetime = 5f;
    
    [Tooltip("Size of the damaging area. Keep the height lower than the player's jump so it can be cleared.")]
    public Vector2 waveSize = new Vector2(0.8f, 0.6f);
    
    [Tooltip("Send a wave both ways. Off = only toward the player.")]
    public bool waveBothDirections = true;
    
    [Tooltip("Player HP removed when a wave hits them")]
    public int waveDamage = 2;

    private class Wave {

        public Transform t;
        public float dir;
        public float life;

    }

    private BossMovement movement;
    private BossHealth health;
    private readonly List<Wave> waves = new List<Wave>();
    private bool activated;
    private bool dead;
    private bool hasLastAttack;
    private AttackType lastAttack;

    private void Awake() {

        movement = GetComponent<BossMovement>();
        health = GetComponent<BossHealth>();
        health.onDeath.AddListener(OnBossDeath);
    }

    private void Start() {

        StartCoroutine(Brain());
    }

    private void Update() {

        UpdateWaves();
    }

    // NOTE: Call this from a trigger at the boss room entrance 
    // to wake the boss instead of using activationRange 
    public void Activate() {

        activated = true;
    }

    /
    // AI loop
   
    private IEnumerator Brain() {

        // Sleep until the player gets close
        while (!activated)
        {
            if (activationRange <= 0f ||(movement.player != null &&
                 Vector2.Distance(transform.position, movement.player.position) <= activationRange)) {

                activated = true;
            }
            else {
                yield return null;
            }
        }

        while (!dead) {

            // Hop toward the player a few times
            int hops = Random.Range(hopsBeforeAttackMin, hopsBeforeAttackMax + 1);
            for (int i = 0; i < hops; i++) {

                yield return movement.Hop();
                yield return new WaitForSeconds(Pause(pauseBetweenHops));
            }

            // Then pick and run an attack
            AttackType attack = ChooseAttack();
            lastAttack = attack;
            hasLastAttack = true;

            switch (attack) {

                case AttackType.HighJump:
                    yield return new WaitForSeconds(Pause(jumpAttackWindup));
                    yield return movement.HighJump();
                    break;

                case AttackType.Charge:
                    yield return movement.Charge();
                    break;

                case AttackType.WaveSlam:
                    yield return new WaitForSeconds(Pause(jumpAttackWindup));
                    yield return movement.SlamInPlace();
                    SpawnWaves();
                    yield return new WaitForSeconds(Pause(waveRecoverTime));
                    break;
            }

            yield return new WaitForSeconds(Pause(pauseAfterAttack));
        }
    }

    private float Pause(float seconds) {

        return health.InPhaseTwo ? seconds * phaseTwoPauseMultiplier : seconds;
    }

    // Weighted random pick. The attack just used is made less likely so
    // the boss doesn't spam the same thing, but it can still repeat.
    private AttackType ChooseAttack() {

        float[] weights = new float[3];
        weights[(int)AttackType.HighJump] = highJumpWeight;
        weights[(int)AttackType.Charge] = chargeWeight;
        weights[(int)AttackType.WaveSlam] = health.InPhaseTwo ? waveSlamWeight : 0f;

        if (hasLastAttack) weights[(int)lastAttack] *= 0.35f;

        float total = weights[0] + weights[1] + weights[2];
        if (total <= 0f) return AttackType.HighJump;

        float roll = Random.value * total;
        for (int i = 0; i < weights.Length; i++) {
            
            if (roll < weights[i]) return (AttackType)i;
            roll -= weights[i];
        }
        return AttackType.HighJump;
    }

   
    // Waves
   
    private void SpawnWaves() {

        if (wavePrefab == null) {

            print("BossAttack: no Wave Prefab assigned.");
            return;
        }

        Bounds b = movement.Bounds;
        float y = b.min.y + waveSize.y * 0.5f + 0.05f;   // sits just above the floor

        float towardPlayer = 1f;
        if (movement.player != null)
            towardPlayer = movement.player.position.x >= transform.position.x ? 1f : -1f;

        if (waveBothDirections) {

            CreateWave(new Vector2(b.center.x, y), 1f);
            CreateWave(new Vector2(b.center.x, y), -1f);
        }
        else {

            CreateWave(new Vector2(b.center.x, y), towardPlayer);
        }
    }

    private void CreateWave(Vector2 position, float dir) {

        GameObject obj = Instantiate(wavePrefab, position, Quaternion.identity);
        Vector3 scale = obj.transform.localScale;
        scale.x = Mathf.Abs(scale.x) * dir;   // flip the sprite to face its travel direction
        obj.transform.localScale = scale;

        waves.Add(new Wave { t = obj.transform, dir = dir, life = waveLifetime });
    }

    // Moves every wave, hurts the player on overlap, removes waves that hit a wall.
    // The player avoids damage by being in the air when the wave passes under them.
    private void UpdateWaves() {

        for (int i = waves.Count - 1; i >= 0; i--) {

            Wave w = waves[i];
            if (w.t == null) { waves.RemoveAt(i); continue; }

            float step = waveSpeed * Time.deltaTime;
            w.life -= Time.deltaTime;

            Vector2 pos = w.t.position;
            bool blocked = Physics2D.Raycast(pos, new Vector2(w.dir, 0f),
                                             waveSize.x * 0.5f + step, movement.wallMask);
            if (blocked || w.life <= 0f) {

                Destroy(w.t.gameObject);
                waves.RemoveAt(i);
                continue;
            }

            w.t.position = pos + new Vector2(w.dir * step, 0f);

            Collider2D[] hits = Physics2D.OverlapBoxAll(w.t.position, waveSize, 0f);
            foreach (Collider2D hit in hits) {

                PlayerHealth ph = hit.GetComponentInParent<PlayerHealth>();
                if (ph != null) ph.HitByEnemy(w.t.position, waveDamage);   // player i-frames stop repeat hits
            }
        }
    }


    // Touch damage

    private void OnCollisionStay2D(Collision2D collision) {

        TryHurtPlayer(collision.collider);
    }

    private void OnTriggerStay2D(Collider2D other) {

        TryHurtPlayer(other);
    }

    private void TryHurtPlayer(Collider2D other) {

        if (!damageOnTouch || dead) return;
        PlayerHealth ph = other.GetComponentInParent<PlayerHealth>();
        if (ph != null) ph.HitByEnemy(transform.position, touchDamage);
    }

    
    // Death
  
    private void OnBossDeath() {

        dead = true;
        StopAllCoroutines();
        movement.StopAndReset();

        foreach (Wave w in waves) {

            if (w.t != null) Destroy(w.t.gameObject);
        }
        waves.Clear();
    }

    private void OnDrawGizmosSelected() {

        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, activationRange);
    }
}
