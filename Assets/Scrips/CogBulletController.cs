using UnityEngine;

public class CogBulletController : MonoBehaviour
{
    Rigidbody2D rb;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void OnBecameInvisible()
    {
        Destroy(gameObject);
    }

    public void Launch(Vector2 direction, float force)
    {
        rb.AddForce(direction * force, ForceMode2D.Impulse);
    }

    void OnCollisionEnter2D(Collision2D other)
    {
        EnemyController enemyCon = other.collider.GetComponent<EnemyController>();
        if (enemyCon != null)
        {
            enemyCon.Fix();
        }
        Destroy(gameObject);
    }
}
