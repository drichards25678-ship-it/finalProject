using UnityEngine;

public class FootCollider2 : MonoBehaviour
{
    public float jumpForce = 10f;
    private Rigidbody2D player;

    void Start()
    {
        player = GetComponentInParent<Rigidbody2D>();
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Enemy") && player.linearVelocity.y < 0f)
        {
            player.linearVelocity = new Vector2(player.linearVelocity.x, jumpForce);
            Destroy(collision.gameObject);
        }
    }
}