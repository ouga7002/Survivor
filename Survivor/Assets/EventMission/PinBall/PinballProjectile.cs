
using System.Collections.Generic;
using UnityEngine;

public class PinballProjectile : MonoBehaviour
{
    [Header("移動・持続設定")]
    [SerializeField] private float moveSpeed = 12.0f;
    [SerializeField] private float duration = 8.0f;
    [SerializeField] private float screenMargin = 0.05f;

    [Header("ダメージ設定")]
    [SerializeField] private float damage = 50.0f;
    [SerializeField] private float damageInterval = 0.25f;

    [Header("反射対象のタグ")]
    [SerializeField]
    private string[] reflectTags =
    {
        "Enemy",
        "Player",
        "Boss"
    };

    [Header("反射設定")]
    [SerializeField] private float reflectOffset = 0.05f;

    private Vector2 moveDirection;
    private float lifeTimer;
    private Camera mainCamera;

    private readonly Dictionary<Transform, float> hitTimers
        = new Dictionary<Transform, float>();

    private readonly HashSet<Collider2D> touchingTargets
        = new HashSet<Collider2D>();

    private void Start()
    {
        mainCamera = Camera.main;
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

        transform.Translate(moveDirection * moveSpeed * dt);

        KeepInsideCamera();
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
        if (mainCamera == null)
            return;

        Vector3 viewPos =
            mainCamera.WorldToViewportPoint(transform.position);

        if (viewPos.x < screenMargin && moveDirection.x < 0)
            moveDirection.x *= -1f;

        if (viewPos.x > 1f - screenMargin && moveDirection.x > 0)
            moveDirection.x *= -1f;

        if (viewPos.y < screenMargin && moveDirection.y < 0)
            moveDirection.y *= -1f;

        if (viewPos.y > 1f - screenMargin && moveDirection.y > 0)
            moveDirection.y *= -1f;

        moveDirection.Normalize();
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        ProcessCollision(other);
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        touchingTargets.Remove(other);
    }

    private void ProcessCollision(Collider2D other)
    {
        if (!IsReflectTarget(other))
            return;

        if (touchingTargets.Contains(other))
            return;

        touchingTargets.Add(other);

        // プレイヤー以外にはダメージを与える
        if (!other.CompareTag("Player"))
        {
            Transform target = other.transform;

            if (!hitTimers.TryGetValue(target, out float nextHitTime)
                || Time.time >= nextHitTime)
            {
                other.SendMessageUpwards(
                    "TakeDamage",
                    damage,
                    SendMessageOptions.DontRequireReceiver
                );

                hitTimers[target] = Time.time + damageInterval;
            }
        }

        // プレイヤーも敵もボスも反射する
        ReflectFromTarget(other);
    }

    private bool IsReflectTarget(Collider2D other)
    {
        foreach (string targetTag in reflectTags)
        {
            if (other.CompareTag(targetTag))
                return true;
        }

        return false;
    }

    private void ReflectFromTarget(Collider2D target)
    {
        Vector2 closestPoint =
            target.ClosestPoint(transform.position);

        Vector2 normal =
            ((Vector2)transform.position - closestPoint).normalized;

        if (normal.sqrMagnitude < 0.001f)
        {
            moveDirection *= -1f;
            return;
        }

        moveDirection = Vector2.Reflect(
            moveDirection,
            normal
        ).normalized;

        transform.position +=
            (Vector3)(normal * reflectOffset);
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;

        Gizmos.DrawWireSphere(
            transform.position,
            0.3f
        );
    }
}
