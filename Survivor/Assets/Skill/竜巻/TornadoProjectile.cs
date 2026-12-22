using System.Collections.Generic;
using UnityEngine;

public class TornadoProjectile : MonoBehaviour
{
    [Header("移動・持続設定")]
    [SerializeField] private float moveSpeed = 4.5f;
    [SerializeField] private float duration = 5.0f;
    [SerializeField] private float changeDirInterval = 1.2f;

    [Header("巻き込み設定")]
    [SerializeField] private float pullForce = 6.0f;
    [SerializeField] private float pullRadius = 2.0f;

    [Tooltip("このタグの敵を竜巻に引き寄せます")]
    [SerializeField]
    private List<string> pullTags = new List<string>
    {
        "Enemy"
    };

    [Header("ダメージ設定")]
    [SerializeField] private float damageInterval = 0.25f;

    [Tooltip("このタグの敵に継続ダメージを与えます")]
    [SerializeField]
    private List<string> damageTags = new List<string>
    {
        "Enemy"
    };

    private float damage;
    private Vector2 moveDirection;

    private float dirTimer;
    private float lifeTimer;

    // 敵ごとの次回ダメージまでの時間
    private readonly Dictionary<Transform, float> hitTimers =
        new Dictionary<Transform, float>();

    private TornadoSkill owner;
    private bool notifiedOwner = false;

    public void Initialize(float skillDamage, TornadoSkill skillOwner)
    {
        damage = skillDamage;
        owner = skillOwner;

        PickRandomDirection();
    }

    private void Update()
    {
        float dt = Time.deltaTime;

        lifeTimer += dt;

        if (lifeTimer >= duration)
        {
            Destroy(gameObject);
            return;
        }

        // 一定時間ごとに移動方向を変更
        dirTimer += dt;

        if (dirTimer >= changeDirInterval)
        {
            PickRandomDirection();
            dirTimer = 0f;
        }

        // 移動
        transform.Translate(
            moveDirection * moveSpeed * dt,
            Space.World
        );

        KeepInsideCamera();

        // 敵の巻き込みと継続ダメージ
        ProcessPullAndDamage(dt);
    }

    private void PickRandomDirection()
    {
        float angle = Random.Range(0f, 360f) * Mathf.Deg2Rad;

        moveDirection = new Vector2(
            Mathf.Cos(angle),
            Mathf.Sin(angle)
        ).normalized;
    }

    private void KeepInsideCamera()
    {
        Camera cam = Camera.main;

        if (cam == null)
            return;

        Vector3 viewPos = cam.WorldToViewportPoint(transform.position);

        if (viewPos.x < 0.05f && moveDirection.x < 0)
            moveDirection.x *= -1f;

        if (viewPos.x > 0.95f && moveDirection.x > 0)
            moveDirection.x *= -1f;

        if (viewPos.y < 0.05f && moveDirection.y < 0)
            moveDirection.y *= -1f;

        if (viewPos.y > 0.95f && moveDirection.y > 0)
            moveDirection.y *= -1f;
    }

    private void ProcessPullAndDamage(float dt)
    {
        Collider2D[] hits = Physics2D.OverlapCircleAll(
            transform.position,
            pullRadius
        );

        // 同じ敵に複数のColliderが付いていても一度だけ処理する
        HashSet<Transform> processedTargets = new HashSet<Transform>();

        // 今回ダメージ範囲内にいる敵
        HashSet<Transform> currentDamageTargets = new HashSet<Transform>();

        foreach (Collider2D hit in hits)
        {
            if (hit == null)
                continue;

            Transform target = GetTargetTransform(hit);

            if (target == null)
                continue;

            if (!processedTargets.Add(target))
                continue;

            bool canPull = HasMatchingTag(hit, target, pullTags);
            bool canDamage = HasMatchingTag(hit, target, damageTags);

            // 巻き込み対象なら引き寄せる
            if (canPull)
            {
                PullTarget(target, dt);
            }

            // ダメージ対象なら継続ダメージを処理
            if (canDamage)
            {
                currentDamageTargets.Add(target);
                DamageTarget(target, dt);
            }
        }

        // ダメージ範囲から出た敵のタイマーを削除
        List<Transform> removeTargets = new List<Transform>();

        foreach (var pair in hitTimers)
        {
            if (pair.Key == null || !currentDamageTargets.Contains(pair.Key))
            {
                removeTargets.Add(pair.Key);
            }
        }

        foreach (Transform target in removeTargets)
        {
            hitTimers.Remove(target);
        }
    }

    private Transform GetTargetTransform(Collider2D hit)
    {
        if (hit.attachedRigidbody != null)
            return hit.attachedRigidbody.transform;

        return hit.transform;
    }

    private bool HasMatchingTag(
        Collider2D hit,
        Transform target,
        List<string> tags
    )
    {
        if (tags == null || tags.Count == 0)
            return false;

        foreach (string tagName in tags)
        {
            if (string.IsNullOrEmpty(tagName))
                continue;

            if (hit.CompareTag(tagName))
                return true;

            if (target.CompareTag(tagName))
                return true;
        }

        return false;
    }

    private void PullTarget(Transform target, float dt)
    {
        Vector2 toCenter =
            (Vector2)transform.position - (Vector2)target.position;

        if (toCenter.sqrMagnitude <= 0.0001f)
            return;

        target.position += (Vector3)(
            toCenter.normalized * pullForce * dt
        );
    }

    private void DamageTarget(Transform target, float dt)
    {
        if (!hitTimers.ContainsKey(target))
        {
            hitTimers[target] = 0f;
        }

        hitTimers[target] -= dt;

        if (hitTimers[target] <= 0f)
        {
            hitTimers[target] = damageInterval;

            // 親オブジェクト側にTakeDamageがある場合にも対応
            target.gameObject.SendMessageUpwards(
                "TakeDamage",
                damage,
                SendMessageOptions.DontRequireReceiver
            );
        }
    }

    private void OnDestroy()
    {
        // 破棄通知は一度だけ行う
        if (notifiedOwner)
            return;

        notifiedOwner = true;

        if (owner != null)
        {
            owner.OnTornadoDestroyed();
        }
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.cyan;
        Gizmos.DrawWireSphere(transform.position, pullRadius);
    }
}