
using UnityEngine;

public class PlayerAttack : MonoBehaviour
{
    public SpriteRenderer slash;

    public float attackCooldown = 0.4f;
    private float nextAttackTime;

    [Header("Sound")]
    public AudioClip slashSound;
    [Range(0f,1f)] public float slashVolume = 0.7f;
    AudioSource audioSource;

    public Sprite[] leftSlashes;
    public Sprite[] rightSlashes;
    public float slashDistance = 0.55f;
    public float slashDuation = 0.25f;
    public Animator slashAnimator;
    public float slashHeight = -0.55f;

    [Header("Damage")]
    public int damage = 1;
    [Tooltip("Size of the area in front of the player that gets hit")]
    public Vector2 hitboxSize = new Vector2(0.6f, 0.5f);
    public Vector2 knockbackForce = new Vector2(2f, 1.5f);
    public float knockbackTime = 0.2f;

    PlayerMovement playerMovement;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        playerMovement = GetComponent<PlayerMovement>();
        slash.enabled = false;
        audioSource = GetComponent<AudioSource>();
        
    }

    // Update is called once per frame
    void Update()
    {
      
        if (Time.time >= nextAttackTime && Input.GetMouseButtonDown(0))
        {
            if (playerMovement.IsFacingRight())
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
            CancelInvoke(nameof(HideSlash));
            Invoke(nameof(HideSlash), slashDuation);

            // Damage every enemy inside a box where the slash is
            Vector2 center = AttackCenter(playerMovement.IsFacingRight());
            Collider2D[] hits = Physics2D.OverlapBoxAll(center, hitboxSize, 0f);
            foreach (Collider2D hit in hits)
            {
                // NEW: the boss. It takes damage but is not knocked back. Added by Craig Takahashi
                // (BossHealth ignores duplicate hits in the same swing.)
                BossHealth boss = hit.GetComponentInParent<BossHealth>();
                if (boss != null)
                {
                    boss.TakeHit(damage);
                    continue;
                }

                // Regular slimes (unchanged)
                SlimeHealth slime = hit.GetComponentInParent<SlimeHealth>();
                if (slime != null)
                {
                    slime.TakeHit(damage);
                    SlimeMovement move = slime.GetComponent<SlimeMovement>();
                    if (move != null)
                    {
                        float dir = (slime.transform.position.x > transform.position.x) ? 1f : -1f;
                        move.Knockback(new Vector2 (knockbackForce.x * dir, knockbackForce.y), knockbackTime);
                    }
                }
            }

            print("Attack!");
            nextAttackTime = Time.time + attackCooldown;

        }
    }

    void HideSlash()
    {
        slash.enabled = false;
    }

    // Where the slash (and its hitbox) appears in the world, for facing right or left.
    // Same math as the slash's localPosition, converted to a world position.
    Vector2 AttackCenter(bool facingRight)
    {
        float x = facingRight ? slashDistance : -slashDistance;
        return transform.TransformPoint(new Vector3(x, slashHeight, 0f));
    }

    // Draws both hitboxes (right and left) as red boxes in the Scene view
    // whenever the Player is selected - also outside Play mode.
    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireCube(AttackCenter(true), hitboxSize);
        Gizmos.DrawWireCube(AttackCenter(false), hitboxSize);
    }
}
