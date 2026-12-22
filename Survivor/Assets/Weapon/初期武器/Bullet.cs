
using UnityEngine;
using System.Collections.Generic;

public class Bullet : MonoBehaviour
{
    [Header("弾丸設定")]
    [SerializeField] private float bulletSpeed = 12f;
    [SerializeField] private float lifeTime = 3.0f;

    private Vector3 moveDir;
    private float damage;

    // 通常弾が敵に当たったか
    private bool hasHit = false;

    // 貫通するか
    private bool canPierce = false;

    // 貫通弾がすでに攻撃した敵を記録
    private HashSet<EnemyHealth> hitEnemies =
        new HashSet<EnemyHealth>();

    // 発射時の初期化
    // canPierceを省略した場合は通常弾になる
    public void Initialize(
        Vector3 direction,
        float attackPower,
        bool canPierce = false)
    {
        moveDir = direction.normalized;
        damage = attackPower;
        this.canPierce = canPierce;

        hasHit = false;

        hitEnemies.Clear();

        Destroy(gameObject, lifeTime);
    }

    private void Update()
    {
        // 通常弾は命中後に移動しない
        // 貫通弾は命中後も移動し続ける
        if (!hasHit)
        {
            transform.position +=
                moveDir * bulletSpeed * Time.deltaTime;
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (hasHit) return;

        string objName = collision.name.ToLower();

        // 敵またはボスか判定
        if (
            collision.CompareTag("Enemy") ||
            collision.CompareTag("Boss") ||
            objName.Contains("enemy") ||
            objName.Contains("boss") ||
            objName.Contains("中ボス")
        )
        {
            EnemyHealth enemyHealth =
                collision.GetComponent<EnemyHealth>();

            if (enemyHealth == null) return;

            // 貫通弾が同じ敵に再度当たった場合は無視
            if (canPierce && hitEnemies.Contains(enemyHealth))
            {
                return;
            }

            // ダメージを与える
            enemyHealth.TakeDamage(damage);

            // 吸血スキルへの通知
            VampireSkill vampire =
                FindFirstObjectByType<VampireSkill>();

            if (vampire != null)
            {
                vampire.OnWeaponHit(damage);
            }

            if (canPierce)
            {
                // 貫通弾：攻撃した敵を記録して移動を続ける
                hitEnemies.Add(enemyHealth);
            }
            else
            {
                // 通常弾：命中したら消滅
                hasHit = true;
                Destroy(gameObject);
            }
        }
    }
}
