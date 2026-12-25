using UnityEngine;

public class PlayerCombat : MonoBehaviour
{
    public Transform attackPoint;
    public LayerMask enemyLayers;
    public Animator animator;

    public float attackRange = 0.5f;
    public int attackDamage = 40;
    public bool isBlocking = false;

    public GameObject hitEffect;

    public void DamageEnemy()
    {
        Collider2D[] hitEnemies = Physics2D.OverlapCircleAll(
            attackPoint.position,
            attackRange,
            enemyLayers
        );

        foreach (Collider2D enemy in hitEnemies)
        {
            Enemy enemyScript = enemy.GetComponent<Enemy>();

            if (enemyScript != null)
            {
                enemyScript.TakeDamage(attackDamage);

                if (hitEffect != null)
                {
                    Instantiate(
                        hitEffect,
                        enemy.transform.position,
                        Quaternion.identity
                    );
                }
            }
        }
    }

    void Update()
    {
        if (Input.GetKey(KeyCode.Q))
        {
            isBlocking = true;
            animator.SetBool("Block", true);
        }
        else
        {
            isBlocking = false;
            animator.SetBool("Block", false);
        }

        if (Input.GetKeyDown(KeyCode.E))
        {
            animator.SetTrigger("Attack");
        }
    }

    public void OnDrawGizmosSelected()
    {
        if (attackPoint == null)
            return;

        Gizmos.DrawWireSphere(attackPoint.position, attackRange);
    }
}