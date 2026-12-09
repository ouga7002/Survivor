using UnityEngine;
using System.Collections.Generic;

public class NeedleProjectile : MonoBehaviour
{
    private Rigidbody2D rb;

    private float damage;
    private float lifeTime;

    // すでにダメージを与えた敵を記録
    private HashSet<EnemyHealth> hitEnemies = new HashSet<EnemyHealth>();

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    public void Initialize(
        Vector2 direction,
        float damage,
        float moveSpeed,
        float lifeTime)
    {
        this.damage = damage;
        this.lifeTime = lifeTime;

        if (rb != null)
        {
            rb.linearVelocity = direction.normalized * moveSpeed;
        }

        Destroy(gameObject, lifeTime);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        EnemyHealth enemy = other.GetComponent<EnemyHealth>();

        // Colliderの子オブジェクトにEnemyHealthがある場合にも対応
        if (enemy == null)
        {
            enemy = other.GetComponentInParent<EnemyHealth>();
        }

        if (enemy == null)
        {
            return;
        }

        // 同じ敵には一度だけダメージを与える
        if (hitEnemies.Contains(enemy))
        {
            return;
        }

        hitEnemies.Add(enemy);

        enemy.TakeDamage(damage);
    }
}
