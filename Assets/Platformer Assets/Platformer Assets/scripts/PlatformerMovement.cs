using UnityEngine;

public class PlatformerMovement : MonoBehaviour
{
    public float moveSpeed = 5f;
    public float jumpForce = 10f;
    public float knockbackForce = 5f;
    public float knockbackTime = 0.3f;
    private float knockbackEnd = 0f;

    private float moveDir = 0f;
    private Rigidbody2D rb;

    private bool isGrounded = false;

    private bool onPlatform = false;
    public Transform groundCheck;
    private bool gettingKnockback = false;
    public float groundCheckRadius = 0.2f;

    public LayerMask groundLayer;

    public LayerMask platformLayer;

    public GameObject SFXPlayer;

    private Animator animator;
    private SpriteRenderer sprite;

    private Vector3 spawnLocation;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        sprite = GetComponent<SpriteRenderer>();
        spawnLocation = transform.position;
    }

    void Update()
    {
        if (Input.GetKey(KeyCode.A)) moveDir = -1;
        if (Input.GetKey(KeyCode.D)) moveDir = 1;

        if (
            (!Input.GetKey(KeyCode.A) && !Input.GetKey(KeyCode.D)) ||
            (Input.GetKey(KeyCode.A) && Input.GetKey(KeyCode.D))
        )
        {
            moveDir = 0;
        }

        if (Time.time >= knockbackEnd)
            rb.linearVelocity = new Vector2(moveDir * moveSpeed, rb.linearVelocity.y);

        if (rb.linearVelocity.x < 0)
        {
            sprite.flipX = true;
        }
        else if (rb.linearVelocity.x > 0)
        {
            sprite.flipX = false;
        }

        animator.SetFloat("Speed", Mathf.Abs(rb.linearVelocity.x));
        animator.SetBool("isJumping", !isGrounded && !onPlatform);

        if (Input.GetKeyDown(KeyCode.Space) && (isGrounded || onPlatform))
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
        }
        if (transform.position.y < -7f)
        {
            transform.position = spawnLocation;
        }
    }

    private void FixedUpdate()
    {
        isGrounded = Physics2D.OverlapCircle(groundCheck.position, groundCheckRadius, groundLayer);
        onPlatform = Physics2D.OverlapCircle(groundCheck.position, groundCheckRadius, platformLayer);
        Collider2D platform = Physics2D.OverlapCircle(groundCheck.position, groundCheckRadius, platformLayer);
        if (onPlatform) transform.SetParent(platform.transform);
        else transform.SetParent(null);
        if (isGrounded) gettingKnockback = false;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Coin"))
        {
            GameObject temp = Instantiate(SFXPlayer, transform.position, Quaternion.identity);
            Destroy(temp, 1f);
            Destroy(collision.gameObject);
        }
        else if (collision.CompareTag("Enemy") && (isGrounded || onPlatform))
        {
            gettingKnockback = true;
            knockbackEnd = Time.time + knockbackTime;

            if (collision.transform.position.x > transform.position.x)
            {
                rb.linearVelocity = new Vector2(-knockbackForce, knockbackForce);
            }
            else
            {
                rb.linearVelocity = new Vector2(knockbackForce, knockbackForce);
            }
        }
    }
}