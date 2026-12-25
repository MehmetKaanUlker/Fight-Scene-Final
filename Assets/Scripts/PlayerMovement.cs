using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    public float moveSpeed = 5f;
    public float jumpForce = 5f;
    private PlayerHealth playerHealth;
    public Rigidbody2D rb;
    public Animator animator;
    public bool canMove = false;

    float moveHorizontal;
    bool isGrounded;
    public bool IsGrounded => isGrounded;

    PlayerCombat playercombat;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        playercombat = GetComponent<PlayerCombat>();
        playerHealth = GetComponent<PlayerHealth>();
    }

    void Update()
    {
        if (!canMove)
        {
            rb.linearVelocity = Vector2.zero;
            return;
        }
        if (playerHealth != null && playerHealth.isDead)
        {
            rb.linearVelocity = Vector2.zero;
            return;
        }
        moveHorizontal = 0;

        if (Input.GetKey(KeyCode.A))
        {
            moveHorizontal = -1;
        }

        if (Input.GetKey(KeyCode.D))
        {
            moveHorizontal = 1;
        }

        animator.SetFloat("Speed", Mathf.Abs(moveHorizontal));

        if (Input.GetKeyDown(KeyCode.Space) && isGrounded)
        {
            rb.AddForce(Vector2.up * jumpForce, ForceMode2D.Impulse);
            isGrounded = false;
        }
    }

    void CharacterAttack()
    {
        if (Input.GetKeyDown(KeyCode.E)&&moveHorizontal==0)
        {
            animator.SetTrigger("Attack");
            playercombat.DamageEnemy();
        }
    }

    void CharacterRunAttack()
    {
        if (Input.GetKeyDown(KeyCode.E) && moveHorizontal > 0 || Input.GetKeyDown(KeyCode.E)&& moveHorizontal < 0)
        {
            animator.SetTrigger("RunAttack");
            playercombat.DamageEnemy();

        }
    }

    void FixedUpdate()
    {
        rb.linearVelocity = new Vector2(
            moveHorizontal * moveSpeed,
            rb.linearVelocity.y
        );
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
        {
            isGrounded = true;
        }
    }
}