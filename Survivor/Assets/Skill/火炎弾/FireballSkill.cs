
using UnityEngine;
using System.Collections;

public class FireballSkill : MonoBehaviour, ISkillUnlockable, ILevelableSkill
{
    public string SkillId => "fireball";

    // ==============================
    // レベル設定
    // ==============================

    [Header("スキルレベル設定")]
    [SerializeField] private int maxLevel = 3;

    private int currentLevel = 0;

    public int CurrentLevel => currentLevel;
    public int MaxLevel => maxLevel;

    // ==============================
    // 参照設定
    // ==============================

    [Header("参照設定")]
    [SerializeField] private GameObject fireballPrefab;
    [SerializeField] private Transform firePoint;

    // ==============================
    // 攻撃設定
    // ==============================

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

    // ==============================
    // 連続発射設定
    // ==============================

    [Header("連続発射設定")]

    [Tooltip("火炎弾を追加発射する間隔")]
    [SerializeField] private float additionalShotInterval = 0.5f;

    // ==============================
    // 弾の向き設定
    // ==============================

    [Header("弾の向き設定")]

    [Tooltip("スプライトの向きが逆の場合は180にする")]
    [SerializeField] private float rotationOffset = 180f;

    // ==============================
    // 爆発エフェクト
    // ==============================

    [Header("爆発エフェクト")]

    [SerializeField] private GameObject explosionPrefab;

    [SerializeField] private float explosionEffectLifetime = 1f;

    // ==============================
    // 内部変数
    // ==============================

    private bool isUnlocked = false;

    private float attackTimer = 0f;

    private Coroutine shootingCoroutine;

    // ==============================
    // 初期設定
    // ==============================

    void Start()
    {
        if (firePoint == null)
        {
            firePoint = transform;
        }

        maxLevel = Mathf.Max(1, maxLevel);
    }

    // ==============================
    // 更新処理
    // ==============================

    void Update()
    {
        if (!isUnlocked) return;

        if (fireballPrefab == null) return;

        attackTimer += Time.deltaTime;

        if (attackTimer < attackInterval) return;

        // 連続発射中は次の攻撃を開始しない
        if (shootingCoroutine != null) return;

        Transform target = FindClosestEnemy();

        if (target == null) return;

        attackTimer = 0f;

        shootingCoroutine = StartCoroutine(
            ShootFireballSequence(target)
        );
    }

    // ==============================
    // 最も近い敵を検索
    // ==============================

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

    // ==============================
    // 火炎弾の連続発射
    // ==============================

    IEnumerator ShootFireballSequence(Transform target)
    {
        // 現在のレベルに応じて発射数を決定
        int shotCount = currentLevel;

        shotCount = Mathf.Clamp(
            shotCount,
            1,
            maxLevel
        );

        for (int i = 0; i < shotCount; i++)
        {
            if (!isUnlocked) break;

            if (target == null) break;

            // 火炎弾を発射
            ShootFireball(target);

            // 最後の1発でなければ待機
            if (i < shotCount - 1)
            {
                yield return new WaitForSeconds(
                    additionalShotInterval
                );
            }
        }

        shootingCoroutine = null;
    }

    // ==============================
    // 火炎弾発射
    // ==============================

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

    // ==============================
    // スキル解放
    // ==============================

    public void SetSkillUnlocked(bool unlocked)
    {
        isUnlocked = unlocked;

        if (!unlocked)
        {
            attackTimer = 0f;

            currentLevel = 0;

            if (shootingCoroutine != null)
            {
                StopCoroutine(shootingCoroutine);

                shootingCoroutine = null;
            }
        }
        else
        {
            // 初回取得時はレベル1
            if (currentLevel == 0)
            {
                currentLevel = 1;
            }
        }

        Debug.Log(
            unlocked
                ? $"火炎弾スキルを獲得！ Lv.{currentLevel}"
                : "火炎弾スキルを未獲得状態にしました"
        );
    }

    // ==============================
    // レベルアップ
    // ==============================

    public bool LevelUp()
    {
        if (!isUnlocked) return false;

        if (currentLevel >= maxLevel) return false;

        currentLevel++;

        Debug.Log(
            $"火炎弾スキルがレベルアップ！ 現在 Lv.{currentLevel}"
        );

        return true;
    }
}
