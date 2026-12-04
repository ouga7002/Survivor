
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(CircleCollider2D))]
public class FireballProjectile : MonoBehaviour
{
    private Rigidbody2D rb;

    private Vector2 moveDirection;

    private float damage;
    private float moveSpeed;
    private float lifeTime;
    private float explosionRadius;

    private GameObject explosionPrefab;
    private float explosionEffectLifetime;

    private bool initialized = false;
    private bool hasExploded = false;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();

        // 火炎弾は物理的に押されない設定
        rb.bodyType = RigidbodyType2D.Kinematic;
        rb.gravityScale = 0f;
        rb.freezeRotation = true;

        CircleCollider2D col =
            GetComponent<CircleCollider2D>();

        col.isTrigger = true;
    }

    // =====================================
    // 初期化
    // =====================================

    public void Initialize(
        Vector2 direction,
        float damage,
        float moveSpeed,
        float lifeTime,
        float explosionRadius,
        GameObject explosionPrefab,
        float explosionEffectLifetime)
    {
        this.moveDirection = direction.normalized;
        this.damage = damage;
        this.moveSpeed = moveSpeed;
        this.lifeTime = lifeTime;
        this.explosionRadius = explosionRadius;
        this.explosionPrefab = explosionPrefab;
        this.explosionEffectLifetime = explosionEffectLifetime;

        initialized = true;

        // 発射後は方向を変えずに直進
        rb.linearVelocity = moveDirection * moveSpeed;

        Destroy(gameObject, lifeTime);
    }

    // =====================================
    // 敵に命中したとき
    // =====================================

    void OnTriggerEnter2D(Collider2D collision)
    {
        if (!initialized || hasExploded) return;

        EnemyHealth enemy =
            collision.GetComponentInParent<EnemyHealth>();

        if (enemy == null) return;

        if (!enemy.gameObject.activeInHierarchy) return;

        Explode();
    }

    // =====================================
    // 爆発処理
    // =====================================

    void Explode()
    {
        if (hasExploded) return;

        hasExploded = true;

        // 火炎弾の移動停止
        rb.linearVelocity = Vector2.zero;

        // 爆発エフェクト
        if (explosionPrefab != null)
        {
            GameObject effect = Instantiate(
                explosionPrefab,
                transform.position,
                Quaternion.identity
            );

            Destroy(effect, explosionEffectLifetime);
        }

        // 爆発範囲内の敵を検索
        Collider2D[] hits =
            Physics2D.OverlapCircleAll(
                transform.position,
                explosionRadius
            );

        // 同じ敵への重複ダメージを防止
        HashSet<EnemyHealth> damagedEnemies =
            new HashSet<EnemyHealth>();

        foreach (Collider2D hit in hits)
        {
            if (hit == null) continue;

            EnemyHealth enemy =
                hit.GetComponentInParent<EnemyHealth>();

            if (enemy == null) continue;

            if (!enemy.gameObject.activeInHierarchy) continue;

            if (damagedEnemies.Contains(enemy)) continue;

            damagedEnemies.Add(enemy);

            enemy.TakeDamage(damage);

            Debug.Log(
                "火炎弾の爆発！ "
                + enemy.name
                + " に "
                + damage
                + " ダメージ"
            );
        }

        Destroy(gameObject);
    }

    // =====================================
    // 爆発範囲の確認
    // =====================================

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;

        Gizmos.DrawWireSphere(
            transform.position,
            explosionRadius
        );
    }
}
