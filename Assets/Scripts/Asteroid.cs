using UnityEngine;

public class Asteroid : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D collision)
    {
        BlockBullet(collision);
    }
    private void OnCollisionEnter2D(Collision2D collision)
    {
        BlockBullet(collision.collider);
    }
    private void BlockBullet(Collider2D collision)
    {
        PooledProjectile bullet = collision.GetComponent<PooledProjectile>();

        if(bullet != null)
        {
            BulletPool.Return(bullet.gameObject);
        }
    }
}
