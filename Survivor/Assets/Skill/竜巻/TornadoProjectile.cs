
using System.Collections.Generic;
using UnityEngine;

public class TornadoProjectile : MonoBehaviour
{
    [Header("移動・持続設定")]
    [SerializeField] private float moveSpeed = 4.5f;
    [SerializeField] private float duration = 5.0f;
    [SerializeField] private float changeDirInterval = 1.2f;

    [Header("巻き込み対象タグ")]
    [SerializeField]
    private string[] pullTags =
    {
        "Enemy",
        "Boss"
    };

    [Header("ダメージ対象タグ")]
    [SerializeField]
    private string[] damageTags =
    {
        "Enemy",
        "Boss"
    };

    [Header("ダメージ・巻き込み設定")]
    [SerializeField] private float damageInterval = 0.25f;
    [SerializeField] private float pullForce = 6.0f;
    [SerializeField] private float pullRadius = 2.0f;

    private float damage;
    private Vector2 moveDirection;

    private float dirTimer;
    private float lifeTimer;

    // 対象ごとの次回ダメージ時刻
    private readonly Dictionary<Collider2D, float> hitTimers
        = new Dictionary<Collider2D, float>();

    // -------------------------
    // 初期化
    // -------------------------

    public void Initialize(float skillDamage)
    {
        damage = skillDamage;
        PickRandomDirection();
    }

    // -------------------------
    // 更新処理
    // -------------------------

    private void Update()
    {
        float dt = Time.deltaTime;

        lifeTimer += dt;

        if (lifeTimer >= duration)
        {
            Destroy(gameObject);
            return;
        }

        dirTimer += dt;

        if (dirTimer >= changeDirInterval)
        {
            PickRandomDirection();
            dirTimer = 0f;
        }

        transform.Translate(
            moveDirection * moveSpeed * dt
        );

        KeepInsideCamera();

        ProcessPullAndDamage();
    }

    // -------------------------
    // ランダム移動方向
    // -------------------------

    private void PickRandomDirection()
    {
        float angle =
            Random.Range(0f, 360f) * Mathf.Deg2Rad;

        moveDirection = new Vector2(
            Mathf.Cos(angle),
            Mathf.Sin(angle)
        ).normalized;
    }

    // -------------------------
    // 画面内反射
    // -------------------------

    private void KeepInsideCamera()
    {
        Camera cam = Camera.main;

        if (cam == null)
            return;

        Vector3 viewPos =
            cam.WorldToViewportPoint(transform.position);

        if (viewPos.x < 0.05f && moveDirection.x < 0)
            moveDirection.x *= -1f;

        if (viewPos.x > 0.95f && moveDirection.x > 0)
            moveDirection.x *= -1f;

        if (viewPos.y < 0.05f && moveDirection.y < 0)
            moveDirection.y *= -1f;

        if (viewPos.y > 0.95f && moveDirection.y > 0)
            moveDirection.y *= -1f;

        moveDirection.Normalize();
    }

    // -------------------------
    // 巻き込み・継続ダメージ
    // -------------------------

    private void ProcessPullAndDamage()
    {
        Collider2D[] hits = Physics2D.OverlapCircleAll(
            transform.position,
            pullRadius
        );

        // 現在範囲内にいる対象を記録
        HashSet<Collider2D> currentTargets =
            new HashSet<Collider2D>();

        foreach (Collider2D hit in hits)
        {
            if (hit == null)
                continue;

            bool canPull = HasMatchingTag(
                hit,
                pullTags
            );

            bool canDamage = HasMatchingTag(
                hit,
                damageTags
            );

            if (!canPull && !canDamage)
                continue;

            currentTargets.Add(hit);

            // 巻き込み
            if (canPull)
            {
                PullTarget(hit);
            }

            // 継続ダメージ
            if (canDamage)
            {
                DamageTarget(hit);
            }
        }

        // 範囲外に出た対象のダメージタイマーを削除
        List<Collider2D> removeTargets =
            new List<Collider2D>();

        foreach (var pair in hitTimers)
        {
            if (pair.Key == null ||
                !currentTargets.Contains(pair.Key))
            {
                removeTargets.Add(pair.Key);
            }
        }

        foreach (Collider2D target in removeTargets)
        {
            hitTimers.Remove(target);
        }
    }

    // -------------------------
    // タグ判定
    // -------------------------

    private bool HasMatchingTag(
        Collider2D target,
        string[] targetTags)
    {
        if (targetTags == null || targetTags.Length == 0)
            return false;

        foreach (string targetTag in targetTags)
        {
            if (string.IsNullOrEmpty(targetTag))
                continue;

            if (target.CompareTag(targetTag))
                return true;
        }

        return false;
    }

    // -------------------------
    // 引き寄せ処理
    // -------------------------

    private void PullTarget(Collider2D target)
    {
        Vector2 toCenter =
            (Vector2)transform.position -
            (Vector2)target.transform.position;

        if (toCenter.sqrMagnitude < 0.0001f)
            return;

        target.transform.position +=
            (Vector3)(
                toCenter.normalized *
                pullForce *
                Time.deltaTime
            );
    }

    // -------------------------
    // 継続ダメージ処理
    // -------------------------

    private void DamageTarget(Collider2D target)
    {
        if (!hitTimers.ContainsKey(target))
        {
            hitTimers[target] = 0f;
        }

        hitTimers[target] -= Time.deltaTime;

        if (hitTimers[target] <= 0f)
        {
            target.SendMessageUpwards(
                "TakeDamage",
                damage,
                SendMessageOptions.DontRequireReceiver
            );

            hitTimers[target] = damageInterval;
        }
    }

    // -------------------------
    // デバッグ表示
    // -------------------------

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.cyan;

        Gizmos.DrawWireSphere(
            transform.position,
            pullRadius
        );
    }
}
