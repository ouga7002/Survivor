using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class SpiritController : MonoBehaviour
{
    [Header("攻撃設定")]
    [SerializeField] private GameObject homingProjectilePrefab;
    [SerializeField] private float attackDamage = 10f;
    [SerializeField] private float attackInterval = 2f;
    [SerializeField] private float projectileSpeed = 5f;
    [SerializeField] private float projectileLifetime = 5f;
    [SerializeField] private float attackRange = 5f;
    [SerializeField] private Transform projectileSpawnPoint;

    [Header("移動設定")]
    [SerializeField] private float moveSpeed = 3f;
    [SerializeField] private float maxPlayerDistance = 2f;

    [Header("敵の探索設定")]
    [SerializeField] private float searchRange = 7f;

    private Rigidbody2D rb;
    private SpriteRenderer spriteRenderer;

    private Transform player;
    private Transform target;

    private float nextAttackTime;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        spriteRenderer = GetComponent<SpriteRenderer>();

        GameObject playerObject =
            GameObject.FindGameObjectWithTag("Player");

        if (playerObject != null)
        {
            player = playerObject.transform;
        }
    }

    void Update()
    {
        if (player == null) return;

        SearchTarget();

        if (target == null) return;

        float distance =
            Vector2.Distance(transform.position, target.position);

        if (distance <= attackRange && Time.time >= nextAttackTime)
        {
            Shoot();
            nextAttackTime = Time.time + attackInterval;
        }
    }

    void FixedUpdate()
    {
        if (player == null)
        {
            rb.linearVelocity = Vector2.zero;
            return;
        }

        Vector2 currentPosition = rb.position;
        Vector2 playerPosition = player.position;

        Vector2 destination = playerPosition;

        if (target != null)
        {
            destination = target.position;
        }

        // プレイヤーから最大距離を超えないようにする
        Vector2 offset = destination - playerPosition;

        if (offset.magnitude > maxPlayerDistance)
        {
            destination =
                playerPosition + offset.normalized * maxPlayerDistance;
        }

        Vector2 direction = destination - currentPosition;

        if (direction.magnitude > 0.1f)
        {
            rb.MovePosition(
                Vector2.MoveTowards(
                    currentPosition,
                    destination,
                    moveSpeed * Time.fixedDeltaTime
                )
            );
        }

        // 左右の移動方向に合わせて反転
        if (spriteRenderer != null)
        {
            if (direction.x > 0.01f)
            {
                spriteRenderer.flipX = false;
            }
            else if (direction.x < -0.01f)
            {
                spriteRenderer.flipX = true;
            }
        }
    }

    // 敵を探索
    void SearchTarget()
    {
        target = null;

        Collider2D[] hits =
            Physics2D.OverlapCircleAll(transform.position, searchRange);

        float nearestDistance = float.MaxValue;

        foreach (Collider2D hit in hits)
        {
            if (!hit.CompareTag("Enemy") && !hit.CompareTag("Boss"))
            {
                continue;
            }

            EnemyHealth enemyHealth =
                hit.GetComponentInParent<EnemyHealth>();

            if (enemyHealth == null || enemyHealth.CurrentHP <= 0)
            {
                continue;
            }

            float distance =
                Vector2.Distance(transform.position, enemyHealth.transform.position);

            if (distance < nearestDistance)
            {
                nearestDistance = distance;
                target = enemyHealth.transform;
            }
        }
    }

    // 追尾弾を発射
    void Shoot()
    {
        if (target == null || homingProjectilePrefab == null) return;

        Vector3 spawnPosition = projectileSpawnPoint != null
            ? projectileSpawnPoint.position
            : transform.position;

        GameObject projectile = Instantiate(
            homingProjectilePrefab,
            spawnPosition,
            Quaternion.identity
        );

        SpiritHomingProjectile homing =
            projectile.GetComponent<SpiritHomingProjectile>();

        if (homing != null)
        {
            homing.Initialize(
                target,
                attackDamage,
                projectileSpeed,
                projectileLifetime
            );
        }
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, searchRange);

        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, attackRange);
    }
}

