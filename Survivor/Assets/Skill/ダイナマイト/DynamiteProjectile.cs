
using UnityEngine;
using System.Collections.Generic;

[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(Collider2D))]
public class DynamiteProjectile : MonoBehaviour
{
    private Rigidbody2D rb;

    private float fuseTime;
    private float explosionDamage;
    private float explosionRadius;
    private float explosionEffectDuration;

    private GameObject explosionEffectPrefab;

    private bool hasExploded = false;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    // DynamiteSkillから投擲情報を受け取る
    public void Launch(
        Vector2 direction,
        float speed,
        float fuse,
        float damage,
        float radius,
        GameObject effectPrefab,
        float effectDuration)
    {
        fuseTime = fuse;
        explosionDamage = damage;
        explosionRadius = radius;
        explosionEffectPrefab = effectPrefab;
        explosionEffectDuration = effectDuration;

        // 飛翔方向へ移動
        rb.linearVelocity = direction.normalized * speed;

        // 一定時間後に爆発
        Invoke(nameof(Explode), fuseTime);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (hasExploded)
            return;

        // プレイヤーには反応しない
        if (other.CompareTag("Player"))
            return;

        // 敵に当たったら爆発
        EnemyHealth enemy =
            other.GetComponentInParent<EnemyHealth>();

        if (enemy != null)
        {
            Explode();
        }
    }

    private void Explode()
    {
        if (hasExploded)
            return;

        hasExploded = true;

        // 飛翔を停止
        if (rb != null)
        {
            rb.linearVelocity = Vector2.zero;
            rb.simulated = false;
        }

        // 当たり判定を停止
        Collider2D col = GetComponent<Collider2D>();

        if (col != null)
        {
            col.enabled = false;
        }

        // 爆発エフェクト生成
        if (explosionEffectPrefab != null)
        {
            GameObject effect = Instantiate(
                explosionEffectPrefab,
                transform.position,
                Quaternion.identity
            );

            Destroy(effect, explosionEffectDuration);
        }

        // 爆発範囲内の敵を取得
        Collider2D[] hitObjects =
            Physics2D.OverlapCircleAll(
                transform.position,
                explosionRadius
            );

        // 同じ敵に複数回ダメージが入らないようにする
        HashSet<EnemyHealth> damagedEnemies =
            new HashSet<EnemyHealth>();

        foreach (Collider2D hit in hitObjects)
        {
            EnemyHealth enemy =
                hit.GetComponentInParent<EnemyHealth>();

            if (enemy == null)
                continue;

            if (damagedEnemies.Contains(enemy))
                continue;

            damagedEnemies.Add(enemy);

            // 既存の敵HP処理を利用
            enemy.TakeDamage(explosionDamage);
        }

        // ダイナマイト本体を削除
        Destroy(gameObject);
    }

    private void OnDrawGizmosSelected()
    {
        // 爆発範囲の確認用
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, explosionRadius);
    }
}
