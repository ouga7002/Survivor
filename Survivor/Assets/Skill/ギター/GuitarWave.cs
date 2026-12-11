
using System.Collections.Generic;
using UnityEngine;

public class GuitarWave : MonoBehaviour
{
    [Header("攻撃設定")]
    [SerializeField] private float startRadius = 0.1f;
    [SerializeField] private float maxRadius = 4f;
    [SerializeField] private float duration = 0.5f;
    [SerializeField] private float ringThickness = 0.6f;

    private float damage;
    private float timer = 0f;

    private SpriteRenderer spriteRenderer;
    private Vector3 initialScale;
    private float baseRadius;

    // この音波ですでに攻撃した敵
    private HashSet<EnemyHealth> hitEnemies = new HashSet<EnemyHealth>();

    private void Start()
    {
        // 初期状態を開始半径に合わせる
        if (baseRadius > 0f)
        {
            float scale = startRadius / baseRadius;
            transform.localScale = initialScale * scale;
        }
    }

    private void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        initialScale = transform.localScale;

        if (spriteRenderer != null && spriteRenderer.sprite != null)
        {
            baseRadius = spriteRenderer.sprite.bounds.extents.x
                * Mathf.Abs(initialScale.x);
        }

        if (baseRadius > 0f)
        {
            float scale = startRadius / baseRadius;
            transform.localScale = initialScale * scale;
        }
    }

    public void Initialize(float damage)
    {
        this.damage = damage;
    }

    private void Update()
    {
        timer += Time.deltaTime;

        float progress = Mathf.Clamp01(timer / duration);
        float currentRadius = Mathf.Lerp(startRadius, maxRadius, progress);

        // 音波の見た目を拡大
        if (baseRadius > 0f)
        {
            float scale = currentRadius / baseRadius;
            transform.localScale = initialScale * scale;
        }

        // リング部分にいる敵を検出
        CheckEnemies(currentRadius);

        // 持続時間が終わったら消滅
        if (timer >= duration)
        {
            Destroy(gameObject);
        }
    }


    private void CheckEnemies(float currentRadius)
    {
        Collider2D[] colliders = Physics2D.OverlapCircleAll(
            transform.position,
            currentRadius
        );

        float innerRadius = Mathf.Max(0f, currentRadius - ringThickness);

        foreach (Collider2D col in colliders)
        {
            EnemyHealth enemy = col.GetComponent<EnemyHealth>();

            if (enemy == null)
            {
                enemy = col.GetComponentInParent<EnemyHealth>();
            }

            if (enemy == null || hitEnemies.Contains(enemy))
            {
                continue;
            }

            // Collider全体の範囲を取得
            Bounds bounds = col.bounds;

            // 音波の中心からColliderまでの最短距離
            Vector2 closestPoint = col.ClosestPoint(transform.position);
            float minDistance = Vector2.Distance(
                transform.position,
                closestPoint
            );

            // Colliderの四隅までの最大距離
            float maxDistance = 0f;

            Vector3[] corners =
            {
            bounds.min,
            new Vector3(bounds.min.x, bounds.max.y),
            new Vector3(bounds.max.x, bounds.min.y),
            bounds.max
        };

            foreach (Vector3 corner in corners)
            {
                float distance = Vector2.Distance(
                    transform.position,
                    corner
                );

                maxDistance = Mathf.Max(maxDistance, distance);
            }

            // Colliderが音波のリング範囲と重なっているか
            if (minDistance <= currentRadius &&
                maxDistance >= innerRadius)
            {
                hitEnemies.Add(enemy);
                enemy.TakeDamage(damage);
            }
        }
    }

}

