using UnityEngine;

public class BossAttack : MonoBehaviour
{
    public Transform player;
    public Animator animator;

    public float attackRange = 3f;
    public float attackCooldown = 2f;
    public int attackDamage = 20;

    public GameObject fireballPrefab;
    public Transform firePoint;
    public float fireballInterval = 10f;

    public GameObject hitEffect;

    private float nextFireballTime;
    private float nextAttackTime;
    private bool isDead = false;

    void Start()
    {
        nextFireballTime = Time.time + fireballInterval;

        if (animator == null)
        {
            animator = GetComponent<Animator>();
        }
    }

    void Update()
    {
        if (isDead)
            return;

        if (Time.time >= nextFireballTime)
        {
            if (fireballPrefab != null && firePoint != null)
            {
                Instantiate(
                    fireballPrefab,
                    firePoint.position,
                    Quaternion.identity
                );

            }

            nextFireballTime = Time.time + fireballInterval;
        }

        if (player == null)
            return;

        float distance = Vector2.Distance(
            transform.position,
            player.position
        );

        if (distance <= attackRange &&
            Time.time >= nextAttackTime)
        {
            animator.SetTrigger("Attack");

            nextAttackTime = Time.time + attackCooldown;
        }
    }

    public void DamagePlayer()
    {
        if (isDead || player == null)
            return;

        float distance = Vector2.Distance(
            transform.position,
            player.position
        );

        if (distance <= attackRange)
        {
            PlayerCombat combat = player.GetComponent<PlayerCombat>();

            if (combat != null && combat.isBlocking)
            {
                return;
            }

            PlayerHealth health = player.GetComponent<PlayerHealth>();

            if (health != null)
            {
                health.TakeDamage(attackDamage);

                if (hitEffect != null)
                {
                    Instantiate(
                        hitEffect,
                        player.position,
                        Quaternion.identity
                    );
                }

            }
        }
    }

    public void BossDied()
    {
        isDead = true;
    }
}