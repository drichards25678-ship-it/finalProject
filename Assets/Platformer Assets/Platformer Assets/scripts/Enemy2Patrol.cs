using UnityEngine;

public class JumpingEnemy : MonoBehaviour
{
    public float speed = 3f;
    public float jumpForce = 7f;
    public Transform pointLeft;
    public Transform pointRight;

    private Rigidbody2D rb;
    private SpriteRenderer sprite;
    private float direction = 1f;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        sprite = GetComponent<SpriteRenderer>();
    }

    void Update()
    {
        // turn at the points n stuff
        if (transform.position.x >= pointRight.position.x) direction = -1f;
        if (transform.position.x <= pointLeft.position.x) direction = 1f;

        float y = rb.linearVelocity.y;

        // jump when landing, DEFINEITELY used the helper
        if (Mathf.Abs(y) < 0.01f) y = jumpForce;

        rb.linearVelocity = new Vector2(direction * speed, y);
        sprite.flipX = direction < 0;
    }
}