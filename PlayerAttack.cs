using UnityEngine;

public class PlayerAttack : MonoBehaviour
{
    public SpriteRenderer slash;

    public float attackCooldown = 0.4f;
    private float nextAttackTime;

    [Header("Sound")]
    public AudioClip slashSound;
    [Range(0f, 1f)] public float slashVolume = 0.7f;
    private AudioSource audioSource;

    public Sprite[] leftSlashes;
    public Sprite[] rightSlashes;
    public float slashDistance = 0.55f;
    public float slashDuration = 0.25f;
    public Animator slashAnimator;
    public float slashHeight = -0.55f;

    [Header("Damage")]
    public int damage = 1;
    [Tooltip("Size of the area in front of the player that gets hit")]
    public Vector2 hitboxSize = new Vector2(0.6f, 0.5f);
    public Vector2 knockbackForce = new Vector2(2f, 1.5f);
    public float knockbackTime = 0.2f;

    private PlayerMovement playerMovement;
    private bool canAttack = true;

    void Start()
    {
        playerMovement = GetComponent<PlayerMovement>();

        if (slash != null)
            slash.enabled = false;

        audioSource = GetComponent<AudioSource>();
    }

    void Update()
    {
        if (!canAttack)
            return;

        if (Time.time >= nextAttackTime && Input.GetMouseButtonDown(0))
        {
            bool facingRight = playerMovement.IsFacingRight();

            if (slash != null)
            {
                slash.transform.localPosition = facingRight
                    ? new Vector3(slashDistance, slashHeight, 0)
                    : new Vector3(-slashDistance, slashHeight, 0);
            }

            if (slashAnimator != null)
                slashAnimator.Play(facingRight ? "SlashRight" : "SlashLeft", 0, 0f);

            if (slash != null)
                slash.enabled = true;

            if (audioSource != null && slashSound != null)
            {
                audioSource.pitch = Random.Range(0.9f, 1.1f);
                audioSource.PlayOneShot(slashSound, slashVolume);
            }

            CancelInvoke(nameof(HideSlash));
            Invoke(nameof(HideSlash), slashDuration);

            // Damage every slime inside the attack box.
            Vector2 center = AttackCenter(facingRight);
            Collider2D[] hits = Physics2D.OverlapBoxAll(center, hitboxSize, 0f);

            foreach (Collider2D hit in hits)
            {
                SlimeHealth slime = hit.GetComponentInParent<SlimeHealth>();

                if (slime != null)
                {
                    slime.TakeHit(damage);

                    SlimeMovement move = slime.GetComponent<SlimeMovement>();

                    if (move != null)
                    {
                        float dir = (slime.transform.position.x > transform.position.x) ? 1f : -1f;
                        move.Knockback(
                            new Vector2(knockbackForce.x * dir, knockbackForce.y),
                            knockbackTime
                        );
                    }
                }
            }

            print("Attack!");
            nextAttackTime = Time.time + attackCooldown;
        }
    }

    public void SetCanAttack(bool value)
    {
        canAttack = value;

        if (!value)
        {
            CancelInvoke(nameof(HideSlash));

            if (slash != null)
                slash.enabled = false;
        }
    }

    void HideSlash()
    {
        if (slash != null)
            slash.enabled = false;
    }

    Vector2 AttackCenter(bool facingRight)
    {
        float x = facingRight ? slashDistance : -slashDistance;
        return transform.TransformPoint(new Vector3(x, slashHeight, 0f));
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireCube(AttackCenter(true), hitboxSize);
        Gizmos.DrawWireCube(AttackCenter(false), hitboxSize);
    }
}
