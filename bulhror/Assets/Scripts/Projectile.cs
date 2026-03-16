using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class Projectile : MonoBehaviour
{
    public float speed = 10f;
    private Vector2 direction;
    private Rigidbody2D rb;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.gravityScale = 0;                 // снаряд не падает
        rb.collisionDetectionMode = CollisionDetectionMode2D.Continuous; // быстрые снаряды не пройдут сквозь
    }

    public void SetDirection(Vector2 dir)
    {
        direction = dir.normalized;
        rb.velocity = direction * speed;
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        Destroy(gameObject); // уничтожаем снаряд при столкновении с чем угодно
    }
}