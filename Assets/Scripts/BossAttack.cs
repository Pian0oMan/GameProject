/***************************************************************
*file: BossAttack.cs
*author: Craig Takahashi
*class: CS 4700 – Game Development
*assignment: Final Program
*date last modified: 12/5/2026
*
*purpose: This script is the King Slime boss's "brain". It sleeps until
*the player comes within activationRange, then slides toward the player
*and jumps at them every jumpInterval seconds. Every time it lands from a
*jump it sends a shockwave along the ground both ways; the waves pass
*UNDER platforms and the player has to jump over them (not possible
*while standing under a low platform). It also hurts the player on touch,
*and when the boss dies it can switch on an object (e.g. the level exit)
*and/or load a scene after a short delay. Needs BossMovement and
*BossHealth on the same GameObject.
*
****************************************************************/
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class BossAttack : MonoBehaviour
{
    private const float FIRST_JUMP_DELAY = 1f;      // pause after waking up before the first jump
    private const float MIN_AIR_TIME = 0.25f;       // shorter "falls" (small bumps) don't make shockwaves
    private const float WAVE_START_OFFSET = 0.6f;   // waves start at the boss's sides
    private const float WAVE_SPRITE_LIFT = 0.3f;    // lifts the sprite so its glow sits on the floor
    private const float WAVE_FRONT_OFFSET = 0.2f;   // the crescent is in front of the sprite's center
    private const float WAVE_FADE_TIME = 0.25f;     // seconds for a wave to fade out
    private const float WALL_CHECK_HEIGHT = 0.15f;  // only things this low stop a wave (walls, not platforms)
    private const float FLOOR_CHECK_DEPTH = 0.05f;  // looks this far under a wave for floor

    [Header("AI")]
    [Tooltip("Boss wakes up when the player is this close. 0 = active immediately.")]
    [SerializeField] private float activationRange = 6f;
    [Tooltip("Seconds between jumps at the player")]
    [SerializeField] private float jumpInterval = 2.5f;

    [Header("Touch Damage")]
    [SerializeField] private bool damageOnTouch = true;
    [Tooltip("Player HP removed when the boss touches them (1 = half a heart)")]
    [SerializeField] private int touchDamage = 1;
    [Tooltip("Seconds between touch hits")]
    [SerializeField] private float touchCooldown = 1.2f;

    [Header("Landing Shockwave")]
    [Tooltip("A prefab with just a SpriteRenderer (shockwave.png). Leave empty for no shockwaves.")]
    [SerializeField] private GameObject wavePrefab;
    [SerializeField] private float waveSpeed = 5f;
    [Tooltip("A wave fades out after travelling this far (or when it hits a wall / runs out of floor)")]
    [SerializeField] private float waveMaxDistance = 9f;
    [Tooltip("Area that hurts the player, from the floor up. Keep the height lower than the player's jump so it can be cleared.")]
    [SerializeField] private Vector2 waveSize = new Vector2(0.35f, 0.5f);
    [Tooltip("Send a wave both ways. Off = only toward the player.")]
    [SerializeField] private bool waveBothDirections = true;
    [Tooltip("Player HP removed when a wave hits them (1 = half a heart)")]
    [SerializeField] private int waveDamage = 1;

    [Header("When defeated")]
    [Tooltip("This object is hidden until the boss dies (drag the level exit here)")]
    [SerializeField] private GameObject unlockOnDeath;
    [Tooltip("Optional: scene to load after the boss dies (e.g. MainMenu). Leave empty to stay.")]
    [SerializeField] private string sceneAfterDeath = "";
    [SerializeField] private float sceneDelay = 3f;

    private BossMovement movement;
    private BossHealth health;
    private List<Wave> waves;
    private bool activated;
    private bool dead;
    private bool wasGrounded;
    private float airTime;
    private float nextJumpTime;
    private float nextTouchTime;

    //function: Awake
    //purpose: Unity calls this first; sets the starting values and finds
    //the other boss scripts on this object
    private void Awake()
    {
        waves = new List<Wave>();
        activated = false;
        dead = false;
        wasGrounded = true;
        airTime = 0f;
        nextJumpTime = 0f;
        nextTouchTime = 0f;

        movement = GetComponent<BossMovement>();
        health = GetComponent<BossHealth>();
        health.onDeath.AddListener(onBossDeath);
    }

    //function: Start
    //purpose: hides the unlockOnDeath object until the boss is beaten
    private void Start()
    {
        if (unlockOnDeath != null)
            unlockOnDeath.SetActive(false);
    }

    //function: Update
    //purpose: every frame: move the shockwaves, face the player, wake up when
    //the player is close, send shockwaves on landing, then slide toward the
    //player and jump at them every jumpInterval seconds
    private void Update()
    {
        updateWaves();

        if (dead) return;

        Transform player = movement.getPlayer();
        if (player == null) return;

        movement.facePlayer();

        // Sleep until the player gets close
        if (!activated)
        {
            if (activationRange <= 0f ||
                Vector2.Distance(transform.position, player.position) < activationRange)
            {
                activated = true;
                nextJumpTime = Time.time + FIRST_JUMP_DELAY;
                print("The King Slime wakes up!");
            }
            return;
        }

        // Landing after a real jump sends out shockwaves
        bool grounded = movement.isGrounded();
        if (!grounded)
        {
            airTime += Time.deltaTime;
        }
        else
        {
            if (!wasGrounded && airTime >= MIN_AIR_TIME)
                spawnWaves();
            airTime = 0f;
        }
        wasGrounded = grounded;

        // Only control movement while on the ground (in the air it follows its jump arc)
        if (!grounded) return;

        if (Time.time >= nextJumpTime)
        {
            movement.jumpAtPlayer();
            nextJumpTime = Time.time + jumpInterval;
        }
        else
        {
            movement.slideTowardPlayer();
        }
    }

    //function: activate
    //purpose: wakes the boss up. Call this from a trigger at the boss room
    //entrance to wake the boss instead of using activationRange
    public void activate()
    {
        activated = true;
        nextJumpTime = Time.time + FIRST_JUMP_DELAY;
    }

    //function: spawnWaves
    //purpose: creates the shockwaves at the boss's feet, both ways or only
    //toward the player
    private void spawnWaves()
    {
        if (wavePrefab == null) return;

        float groundY = transform.position.y;   // the boss's pivot is at its feet

        if (waveBothDirections)
        {
            createWave(-1f, groundY);
            createWave(1f, groundY);
        }
        else
        {
            createWave(movement.isFacingRight() ? 1f : -1f, groundY);
        }
    }

    //function: createWave
    //purpose: spawns one wave at the boss's side, facing its direction
    private void createWave(float dir, float groundY)
    {
        Vector3 position = new Vector3(transform.position.x + dir * WAVE_START_OFFSET,
                                       groundY + WAVE_SPRITE_LIFT, 0f);
        GameObject obj = Instantiate(wavePrefab, position, Quaternion.identity);
        waves.Add(new Wave(obj.transform, dir, groundY));
    }

    //function: updateWaves
    //purpose: moves every wave along the floor, fades out waves that hit a
    //wall, run out of floor or go too far, and hurts the player on overlap.
    //The player avoids damage by being in the air when the wave passes
    private void updateWaves()
    {
        for (int i = waves.Count - 1; i >= 0; i--)
        {
            Wave w = waves[i];
            Transform waveTransform = w.getTransform();
            if (waveTransform == null) { waves.RemoveAt(i); continue; }

            if (w.isFading())
            {
                if (w.fade(Time.deltaTime, WAVE_FADE_TIME))
                {
                    Destroy(waveTransform.gameObject);
                    waves.RemoveAt(i);
                }
                continue;
            }

            float step = waveSpeed * Time.deltaTime;
            float frontX = waveTransform.position.x + w.getDirection() * (WAVE_FRONT_OFFSET + step);

            if (isSolidAt(new Vector2(frontX, w.getGroundY() + WALL_CHECK_HEIGHT)) ||
                !isSolidAt(new Vector2(frontX, w.getGroundY() - FLOOR_CHECK_DEPTH)))
            {
                w.startFade();   // wall ahead, or no more floor
                continue;
            }

            w.move(step);
            if (w.getTravelled() >= waveMaxDistance)
            {
                w.startFade();
                continue;
            }

            Vector2 center = new Vector2(waveTransform.position.x + w.getDirection() * WAVE_FRONT_OFFSET,
                                         w.getGroundY() + waveSize.y / 2f);
            Collider2D[] hits = Physics2D.OverlapBoxAll(center, waveSize, 0f);
            foreach (Collider2D hit in hits)
            {
                PlayerHealth ph = hit.GetComponentInParent<PlayerHealth>();
                if (ph != null)
                {
                    ph.hitByEnemy(waveTransform.position, waveDamage);   // player i-frames stop repeat hits
                    break;
                }
            }
        }
    }

    //function: isSolidAt
    //purpose: returns true if a piece of the level (a solid collider that
    //doesn't move: floor, wall, platform) is at this point. The player,
    //enemies and triggers don't count
    private bool isSolidAt(Vector2 point)
    {
        Collider2D[] hits = Physics2D.OverlapPointAll(point);
        foreach (Collider2D hit in hits)
        {
            if (!hit.isTrigger && hit.attachedRigidbody == null) return true;
        }
        return false;
    }

    //function: OnCollisionStay2D
    //purpose: Unity calls this while touching a solid collider; hurts the player
    private void OnCollisionStay2D(Collision2D collision)
    {
        tryHurtPlayer(collision.collider);
    }

    //function: OnTriggerStay2D
    //purpose: Unity calls this while touching a trigger collider; hurts the player
    private void OnTriggerStay2D(Collider2D other)
    {
        tryHurtPlayer(other);
    }

    //function: tryHurtPlayer
    //purpose: damages the player if the collider belongs to them, at most
    //once every touchCooldown seconds
    private void tryHurtPlayer(Collider2D other)
    {
        if (!damageOnTouch || dead || Time.time < nextTouchTime) return;

        PlayerHealth ph = other.GetComponentInParent<PlayerHealth>();
        if (ph != null)
        {
            ph.hitByEnemy(transform.position, touchDamage);
            nextTouchTime = Time.time + touchCooldown;
        }
    }

    //function: onBossDeath
    //purpose: runs when BossHealth says the boss died: stops it, removes all
    //waves, switches on unlockOnDeath, and starts the countdown to sceneAfterDeath
    private void onBossDeath()
    {
        dead = true;
        movement.stopAndReset();

        foreach (Wave w in waves)
        {
            if (w.getTransform() != null) Destroy(w.getTransform().gameObject);
        }
        waves.Clear();

        if (unlockOnDeath != null) unlockOnDeath.SetActive(true);
        print("King Slime defeated!");

        // The boss object gets destroyed soon (BossHealth),
        // so let the Player run the countdown to the next scene.
        Transform player = movement.getPlayer();
        if (!string.IsNullOrEmpty(sceneAfterDeath) && player != null)
        {
            MonoBehaviour runner = player.GetComponent<PlayerMovement>();
            if (runner != null)
                runner.StartCoroutine(loadSceneLater(sceneAfterDeath, sceneDelay));
        }
    }

    //function: loadSceneLater
    //purpose: waits delay seconds, then loads the named scene
    private static IEnumerator loadSceneLater(string sceneName, float delay)
    {
        yield return new WaitForSeconds(delay);
        SceneManager.LoadScene(sceneName);
    }

    //function: OnDrawGizmosSelected
    //purpose: shows the activation range in the Scene view when selected
    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, activationRange);
    }
}
