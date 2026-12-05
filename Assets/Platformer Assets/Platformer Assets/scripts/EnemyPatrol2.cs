using UnityEngine;

public class EnemyPatrol2 : MonoBehaviour
{
    public float speed = 3f;
    public float hitDuration = 0.5f;
    public Transform pointLeft;
    public Transform pointRight;

    public bool takingDamage = false;
    public bool isDead = false;
    public GameObject deathSFX;
    private Animator animator;
    private Rigidbody2D rb;
    private SpriteRenderer sprite;
    private Transform currentPoint;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        sprite = GetComponent<SpriteRenderer>();
        currentPoint = pointRight;
    }

    void Update()
    {
       if (isDead)
     {
        GameObject temp = Instantiate(deathSFX, transform.position, Quaternion.identity);
        Destroy(temp, 1f);
        Destroy(gameObject);
    return;
        }
        if (takingDamage)
        {
            rb.linearVelocity = new Vector2(0, rb.linearVelocity.y);
            return;
        }
        // used the helper to debug this and it worked so i left it in
        float direction = currentPoint == pointRight ? 1f : -1f;
        rb.linearVelocity = new Vector2(direction * speed, rb.linearVelocity.y);
        sprite.flipX = direction < 0;

      
        float remaining = (currentPoint.position.x - transform.position.x) * direction;

        if (remaining < 0.1f)
        {
            currentPoint = currentPoint == pointRight ? pointLeft : pointRight;
        }
    }

    public void GotHit()
    {
        takingDamage = true;
    
        rb.linearVelocity = new Vector2(0, rb.linearVelocity.y);

        
    }

}