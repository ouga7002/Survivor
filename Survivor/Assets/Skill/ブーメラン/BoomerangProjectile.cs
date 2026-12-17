using UnityEngine;
using System.Collections.Generic;

[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(CircleCollider2D))]
public class BoomerangProjectile : MonoBehaviour
{
    private Transform player;

    private Vector3 outboundTarget;

    private float damage;
    private float outboundDuration;
    private float returnDuration;
    private float arcHeight;

    private float elapsed = 0f;

    private bool isReturning = false;

    // 現在の往路・復路でダメージを与えた敵
    private HashSet<EnemyHealth> hitEnemies =
        new HashSet<EnemyHealth>();

    private CircleCollider2D hitCollider;

    void Awake()
    {
        Rigidbody2D rb = GetComponent<Rigidbody2D>();
        rb.bodyType = RigidbodyType2D.Kinematic;
        rb.gravityScale = 0f;

        hitCollider = GetComponent<CircleCollider2D>();
        hitCollider.isTrigger = true;
    }

    // =====================================
    // 初期設定
    // =====================================

    public void Initialize(
        Transform player,
        Vector3 targetPosition,
        float damage,
        float outboundDuration,
        float returnDuration,
        float arcHeight)
    {
        this.player = player;
        this.outboundTarget = targetPosition;
        this.damage = damage;
        this.outboundDuration = Mathf.Max(0.01f, outboundDuration);
        this.returnDuration = Mathf.Max(0.01f, returnDuration);
        this.arcHeight = arcHeight;
        this.player = player;
        this.outboundStartPosition = transform.position;
        this.outboundTarget = targetPosition;
    }

    // =====================================
    // 移動処理
    // =====================================

    void Update()
    {
        if (player == null)
        {
            Destroy(gameObject);
            return;
        }

        elapsed += Time.deltaTime;

        if (!isReturning)
        {
            // 往路
            float t = Mathf.Clamp01(elapsed / outboundDuration);

            transform.position = CalculateArcPosition(
                outboundStartPosition,
                outboundTarget,
                t
            );

            if (t >= 1f)
            {
                StartReturn();
            }
        }
        else
        {
            // 復路
            float t = Mathf.Clamp01(elapsed / returnDuration);

            transform.position = CalculateArcPosition(
                returnStartPosition,
                player.position,
                t
            );

            if (t >= 1f)
            {
                Destroy(gameObject);
            }
        }

        // ブーメランを回転させる
        transform.Rotate(0f, 0f, 720f * Time.deltaTime);
    }

    private Vector3 outboundStartPosition;
    private Vector3 returnStartPosition;

    // =====================================
    // 弧を描く移動位置を計算
    // =====================================

    Vector3 CalculateArcPosition(
        Vector3 start,
        Vector3 end,
        float t)
    {
        Vector2 direction = (end - start).normalized;

        Vector2 perpendicular = new Vector2(
            -direction.y,
            direction.x
        );

        Vector3 arcOffset =
            perpendicular * (4f * t * (1f - t) * arcHeight);

        return Vector3.Lerp(start, end, t) + arcOffset;
    }

    // =====================================
    // 復路開始
    // =====================================

    void StartReturn()
    {
        isReturning = true;

        elapsed = 0f;

        returnStartPosition = transform.position;

        // 復路用に命中履歴をリセット
        hitEnemies.Clear();
    }

    // =====================================
    // 敵への攻撃判定
    // =====================================

    void OnTriggerEnter2D(Collider2D other)
    {
        CheckHit(other);
    }

    void OnTriggerStay2D(Collider2D other)
    {
        CheckHit(other);
    }

    void CheckHit(Collider2D other)
    {
        EnemyHealth enemy =
            other.GetComponent<EnemyHealth>();

        if (enemy == null)
        {
            enemy = other.GetComponentInParent<EnemyHealth>();
        }

        if (enemy == null) return;

        // EnemyまたはBossタグを持つ敵だけ対象
        bool validTarget = false;

        Transform current = enemy.transform;

        while (current != null)
        {
            if (current.CompareTag("Enemy") ||
                current.CompareTag("Boss"))
            {
                validTarget = true;
                break;
            }

            current = current.parent;
        }

        if (!validTarget) return;

        // 同じ往路・復路では一度だけ攻撃
        if (hitEnemies.Contains(enemy)) return;

        hitEnemies.Add(enemy);

        enemy.TakeDamage(damage);
    }
}
