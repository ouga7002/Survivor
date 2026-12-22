using System.Collections.Generic;
using UnityEngine;

public class TornadoProjectile : MonoBehaviour
{
    [Header("移動・持続設定")]
    [SerializeField] private float moveSpeed = 4.5f;
    [SerializeField] private float duration = 5.0f;
    [SerializeField] private float changeDirInterval = 1.2f;

    [Header("ダメージ・巻き込み設定")]
    [SerializeField] private float damageInterval = 0.25f;
    [SerializeField] private float pullForce = 6.0f;
    [SerializeField] private float pullRadius = 2.0f;
    [SerializeField] private LayerMask enemyLayer;

    private float damage;
    private Vector2 moveDirection;
    private float dirTimer;
    private float lifeTimer;
    private readonly Dictionary<Collider2D, float> hitTimers = new Dictionary<Collider2D, float>();

    public void Initialize(float skillDamage)
    {
        damage = skillDamage;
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

        dirTimer += dt;
        if (dirTimer >= changeDirInterval)
        {
            PickRandomDirection();
            dirTimer = 0f;
        }

        transform.Translate(moveDirection * moveSpeed * dt);
        KeepInsideCamera();
        ProcessPullAndDamage(dt);
    }

    private void PickRandomDirection()
    {
        float angle = Random.Range(0f, 360f) * Mathf.Deg2Rad;
        moveDirection = new Vector2(Mathf.Cos(angle), Mathf.Sin(angle)).normalized;
    }

    private void KeepInsideCamera()
    {
        Camera cam = Camera.main;
        if (cam == null) return;

        Vector3 viewPos = cam.WorldToViewportPoint(transform.position);
        if (viewPos.x < 0.05f && moveDirection.x < 0) moveDirection.x *= -1f;
        if (viewPos.x > 0.95f && moveDirection.x > 0) moveDirection.x *= -1f;
        if (viewPos.y < 0.05f && moveDirection.y < 0) moveDirection.y *= -1f;
        if (viewPos.y > 0.95f && moveDirection.y > 0) moveDirection.y *= -1f;
    }

    private void ProcessPullAndDamage(float dt)
    {
        Collider2D[] hits = Physics2D.OverlapCircleAll(transform.position, pullRadius, enemyLayer);

        foreach (var hit in hits)
        {
            if (hit == null) continue;

            Vector2 toCenter = (Vector2)transform.position - (Vector2)hit.transform.position;
            hit.transform.position += (Vector3)(toCenter.normalized * pullForce * dt);

            if (!hitTimers.ContainsKey(hit))
            {
                hitTimers[hit] = 0f;
            }

            hitTimers[hit] -= dt;
            if (hitTimers[hit] <= 0f)
            {
                hitTimers[hit] = damageInterval;
                hit.SendMessage("TakeDamage", damage, SendMessageOptions.DontRequireReceiver);
            }
        }
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.cyan;
        Gizmos.DrawWireSphere(transform.position, pullRadius);
    }
}