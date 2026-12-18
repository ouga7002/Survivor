using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class CrabController : MonoBehaviour
{
    [Header("蟹のステータス")]
    [SerializeField] private float maxHP = 50f;
    [SerializeField] private float attackDamage = 10f;
    [SerializeField] private float attackInterval = 2f;
    [SerializeField] private float healOnKill = 10f;

    [Header("移動設定")]
    [SerializeField] private float moveSpeed = 3f;
    [SerializeField] private float maxPlayerDistance = 2f;

    [Header("攻撃設定")]
    [SerializeField] private float searchRange = 5f;
    [SerializeField] private float attackRange = 0.5f;

    [Header("死亡時のドロップ")]
    [SerializeField] private GameObject healOrbPrefab;

    private float currentHP;
    private float nextAttackTime;
    private bool isDead = false;

    private Transform player;
    private Transform target;

    private Rigidbody2D rb;
    private SpriteRenderer spriteRenderer;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        spriteRenderer = GetComponent<SpriteRenderer>();

        currentHP = maxHP;

        GameObject playerObject =
            GameObject.FindGameObjectWithTag("Player");

        if (playerObject != null)
        {
            player = playerObject.transform;
        }
    }

    void Update()
    {
        
    }

    // 敵との接触中に攻撃
    void OnCollisionStay2D(Collision2D collision)
    {
        if (isDead) return;

        if (!collision.gameObject.CompareTag("Enemy") &&
            !collision.gameObject.CompareTag("Boss"))
        {
            return;
        }

        if (Time.time < nextAttackTime) return;

        EnemyHealth enemyHealth =
            collision.gameObject.GetComponentInParent<EnemyHealth>();

        if (enemyHealth == null || enemyHealth.CurrentHP <= 0)
        {
            return;
        }

        float beforeHP = enemyHealth.CurrentHP;

        enemyHealth.TakeDamage(attackDamage);

        // この攻撃で敵を倒した場合
        if (beforeHP > 0 && enemyHealth.CurrentHP <= 0)
        {
            Heal(healOnKill);
        }

        nextAttackTime = Time.time + attackInterval;
    }

    void FixedUpdate()
    {
        if (isDead || player == null)
        {
            rb.linearVelocity = Vector2.zero;
            return;
        }

        Vector2 currentPosition = rb.position;
        Vector2 playerPosition = player.position;

        Vector2 destination = playerPosition;

        // 敵が見つかっている場合は敵に接近する
        if (target != null)
        {
            float distance =
                Vector2.Distance(currentPosition, target.position);

            if (distance > attackRange)
            {
                destination = target.position;
            }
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

    // 攻撃対象を探す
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
                Vector2.Distance(transform.position, hit.transform.position);

            if (distance < nearestDistance)
            {
                nearestDistance = distance;
                target = enemyHealth.transform;
            }
        }
    }

    // 蟹の回復
    public void Heal(float amount)
    {
        if (isDead || amount <= 0) return;

        currentHP = Mathf.Min(currentHP + amount, maxHP);
    }

    // 蟹へのダメージ
    public void TakeDamage(float damage)
    {
        if (isDead || damage <= 0) return;

        currentHP -= damage;

        if (currentHP <= 0)
        {
            currentHP = 0;
            Die();
        }
    }

    // 蟹の死亡処理
    void Die()
    {
        if (isDead) return;

        isDead = true;

        rb.linearVelocity = Vector2.zero;

        // 回復オーブを生成
        if (healOrbPrefab != null && GPOrbPool.Instance != null)
        {
            GPOrbPool.Instance.Spawn(
                healOrbPrefab,
                transform.position
            );
        }

        Destroy(gameObject);
    }

    // HP確認用
    public float CurrentHP => currentHP;
    public float MaxHP => maxHP;

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, searchRange);

        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, attackRange);
    }
}

