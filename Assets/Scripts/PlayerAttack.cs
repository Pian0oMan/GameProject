/***************************************************************
*file: PlayerAttack.cs
*author: Aleksandr Andriyan and Craig Takahashi
*class: CS 4700 – Game Development
*assignment: Final Program
*date last modified: 12/5/2026
*
*purpose: This script makes the player attack with the left mouse button.
*It plays the slash animation and sound in front of the player, then
*damages every enemy inside the slash's hitbox: slimes take damage and get
*knocked back, the boss takes damage only.
*
****************************************************************/
using UnityEngine;

public class PlayerAttack : MonoBehaviour
{
    [SerializeField] private SpriteRenderer slash;
    [SerializeField] private float attackCooldown = 0.4f;

    [Header("Sound")]
    [SerializeField] private AudioClip slashSound;
    [Range(0f, 1f)] [SerializeField] private float slashVolume = 0.7f;

    [SerializeField] private Sprite[] leftSlashes;
    [SerializeField] private Sprite[] rightSlashes;
    [SerializeField] private float slashDistance = 0.55f;
    [SerializeField] private float slashDuation = 0.25f;   // how long the slash stays visible
    [SerializeField] private Animator slashAnimator;
    [SerializeField] private float slashHeight = -0.55f;

    [Header("Damage")]
    [SerializeField] private int damage = 1;
    [Tooltip("Size of the area in front of the player that gets hit")]
    [SerializeField] private Vector2 hitboxSize = new Vector2(0.6f, 0.5f);
    [SerializeField] private Vector2 knockbackForce = new Vector2(2f, 1.5f);
    [SerializeField] private float knockbackTime = 0.2f;

    private float nextAttackTime;
    private AudioSource audioSource;
    private PlayerMovement playerMovement;

    //function: Awake
    //purpose: Unity calls this first; sets the starting values
    private void Awake()
    {
        nextAttackTime = 0f;
    }

    //function: Start
    //purpose: finds the player's scripts and hides the slash
    private void Start()
    {
        playerMovement = GetComponent<PlayerMovement>();
        audioSource = GetComponent<AudioSource>();
        slash.enabled = false;
    }

    //function: Update
    //purpose: on left click (if the cooldown is over), shows the slash, plays
    //the sound, and damages every enemy inside the hitbox
    private void Update()
    {
        if (Time.time >= nextAttackTime && Input.GetMouseButtonDown(0))
        {
            if (playerMovement.isFacingRight())
            {
                slash.transform.localPosition = new Vector3(slashDistance, slashHeight, 0);
                slashAnimator.Play("SlashRight", 0, 0f);
            }
            else
            {
                slash.transform.localPosition = new Vector3(-slashDistance, slashHeight, 0);
                slashAnimator.Play("SlashLeft", 0, 0f);
            }
            slash.enabled = true;
            audioSource.pitch = Random.Range(0.9f, 1.1f);
            audioSource.PlayOneShot(slashSound, slashVolume);
            CancelInvoke(nameof(hideSlash));
            Invoke(nameof(hideSlash), slashDuation);

            // Damage every enemy inside a box where the slash is
            Vector2 center = attackCenter(playerMovement.isFacingRight());
            Collider2D[] hits = Physics2D.OverlapBoxAll(center, hitboxSize, 0f);
            foreach (Collider2D hit in hits)
            {
                // The boss takes damage but is not knocked back
                // (BossHealth ignores duplicate hits in the same swing)
                BossHealth boss = hit.GetComponentInParent<BossHealth>();
                if (boss != null)
                {
                    boss.takeHit(damage);
                    continue;
                }

                // Regular slimes
                SlimeHealth slime = hit.GetComponentInParent<SlimeHealth>();
                if (slime != null)
                {
                    slime.takeHit(damage);
                    SlimeMovement move = slime.GetComponent<SlimeMovement>();
                    if (move != null)
                    {
                        float dir = (slime.transform.position.x > transform.position.x) ? 1f : -1f;
                        move.knockback(new Vector2(knockbackForce.x * dir, knockbackForce.y), knockbackTime);
                    }
                }
            }

            print("Attack!");
            nextAttackTime = Time.time + attackCooldown;
        }
    }

    //function: hideSlash
    //purpose: hides the slash sprite (called with Invoke after slashDuation)
    private void hideSlash()
    {
        slash.enabled = false;
    }

    //function: attackCenter
    //purpose: returns where the slash (and its hitbox) appears in the world
    //when facing right or left; same math as the slash's localPosition
    private Vector2 attackCenter(bool facingRight)
    {
        float x = facingRight ? slashDistance : -slashDistance;
        return transform.TransformPoint(new Vector3(x, slashHeight, 0f));
    }

    //function: OnDrawGizmosSelected
    //purpose: draws both hitboxes (right and left) as red boxes in the Scene
    //view whenever the Player is selected, also outside Play mode
    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireCube(attackCenter(true), hitboxSize);
        Gizmos.DrawWireCube(attackCenter(false), hitboxSize);
    }
}
