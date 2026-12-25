using UnityEngine;

public class Fireball : MonoBehaviour
{
    public float speed = 6f;
    public float lifeTime = 5f;

    private Rigidbody2D rb;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.linearVelocity = Vector2.left * speed;

        Destroy(gameObject, lifeTime);
    }

    void OnTriggerEnter2D(Collider2D other)
    {

        if (!other.CompareTag("Player"))
            return;

        PlayerMovement movement = other.GetComponentInParent<PlayerMovement>();
        PlayerCombat combat = other.GetComponentInParent<PlayerCombat>();
        PlayerHealth health = other.GetComponentInParent<PlayerHealth>();

        if (movement == null)
        {
            return;
        }

        if (health == null)
        {
            return;
        }

        if (!movement.IsGrounded)
        {
            Debug.Log("PLAYER HAVADA, HASAR ALMADI!");
        }
        else if (combat != null && combat.isBlocking)
        {
            health.TakeDamage(5);
        }
        else
        {
            health.TakeDamage(15);
        }

        Destroy(gameObject);
    }
}