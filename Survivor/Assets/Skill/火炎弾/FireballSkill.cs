
using UnityEngine;

public class FireballSkill : MonoBehaviour, ISkillUnlockable
{
    public string SkillId => "fireball";

    [Header("参照設定")]
    [SerializeField] private GameObject fireballPrefab;
    [SerializeField] private Transform firePoint;

    [Header("攻撃設定")]
    [Tooltip("火炎弾の攻撃力")]
    [SerializeField] private float damage = 10f;

    [Tooltip("敵を感知する範囲")]
    [SerializeField] private float detectionRange = 8f;

    [Tooltip("攻撃間隔")]
    [SerializeField] private float attackInterval = 3f;

    [Tooltip("火炎弾の移動速度")]
    [SerializeField] private float projectileSpeed = 8f;

    [Tooltip("火炎弾の寿命")]
    [SerializeField] private float projectileLifetime = 5f;

    [Tooltip("爆発範囲")]
    [SerializeField] private float explosionRadius = 2f;

    [Header("弾の向き設定")]
    [Tooltip("スプライトの向きが逆の場合は180にする")]
    [SerializeField] private float rotationOffset = 180f;

    [Header("爆発エフェクト")]
    [SerializeField] private GameObject explosionPrefab;

    [SerializeField] private float explosionEffectLifetime = 1f;

    private bool isUnlocked = false;
    private float attackTimer = 0f;

    void Start()
    {
        if (firePoint == null)
        {
            firePoint = transform;
        }
    }

    void Update()
    {
        if (!isUnlocked) return;
        if (fireballPrefab == null) return;

        attackTimer += Time.deltaTime;

        if (attackTimer < attackInterval) return;

        Transform target = FindClosestEnemy();

        if (target == null) return;

        attackTimer = 0f;

        ShootFireball(target);
    }

    // 最も近い敵を検索
    Transform FindClosestEnemy()
    {
        EnemyHealth[] enemies =
            FindObjectsByType<EnemyHealth>(
                FindObjectsSortMode.None
            );

        Transform closestEnemy = null;
        float closestDistance = detectionRange;

        foreach (EnemyHealth enemy in enemies)
        {
            if (enemy == null) continue;
            if (!enemy.gameObject.activeInHierarchy) continue;

            float distance = Vector2.Distance(
                transform.position,
                enemy.transform.position
            );

            if (distance < closestDistance)
            {
                closestDistance = distance;
                closestEnemy = enemy.transform;
            }
        }

        return closestEnemy;
    }

    // 火炎弾発射
    void ShootFireball(Transform target)
    {
        if (target == null) return;

        // 発射した瞬間の敵の位置から方向を決める
        Vector2 direction =
            ((Vector2)target.position -
             (Vector2)firePoint.position).normalized;

        if (direction.sqrMagnitude <= 0.001f) return;

        float angle =
            Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;

        GameObject fireball = Instantiate(
            fireballPrefab,
            firePoint.position,
            Quaternion.Euler(
                0f,
                0f,
                angle + rotationOffset
            )
        );

        FireballProjectile projectile =
            fireball.GetComponent<FireballProjectile>();

        if (projectile != null)
        {
            projectile.Initialize(
                direction,
                damage,
                projectileSpeed,
                projectileLifetime,
                explosionRadius,
                explosionPrefab,
                explosionEffectLifetime
            );
        }
        else
        {
            Debug.LogError(
                "FireballProjectileがPrefabにありません！"
            );

            Destroy(fireball);
        }
    }

    // スキル解放
    public void SetSkillUnlocked(bool unlocked)
    {
        isUnlocked = unlocked;

        if (!unlocked)
        {
            attackTimer = 0f;
        }

        Debug.Log(
            unlocked
                ? "火炎弾スキルを獲得！"
                : "火炎弾スキルを未獲得状態にしました"
        );
    }
}
