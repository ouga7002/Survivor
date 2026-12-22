using UnityEngine;

public class SpiritHomingProjectile : MonoBehaviour
{
    [Header("追尾設定")]
    [SerializeField] private float rotationSpeed = 360f;

    private Transform target;
    private Rigidbody2D rb;

    private float damage;
    private float moveSpeed;
    private float lifeTime;

    private bool hasHit = false;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    public void Initialize(
        Transform target,
        float damage,
        float moveSpeed,
        float lifeTime)
    {
        this.target = target;
        this.damage = damage;
        this.moveSpeed = moveSpeed;
        this.lifeTime = lifeTime;

        Destroy(gameObject, lifeTime);
    }

    void FixedUpdate()
    {
        if (hasHit || target == null)
        {
            if (rb != null)
            {
                rb.linearVelocity = Vector2.zero;
            }

            return;
        }

        Vector2 direction =
            ((Vector2)target.position - rb.position).normalized;

        float targetAngle =
            Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;

        float currentAngle = rb.rotation;

        float angle = Mathf.MoveTowardsAngle(
            currentAngle,
            targetAngle,
            rotationSpeed * Time.fixedDeltaTime
        );

        rb.MoveRotation(angle);

        Vector2 moveDirection =
            new Vector2(
                Mathf.Cos(angle * Mathf.Deg2Rad),
                Mathf.Sin(angle * Mathf.Deg2Rad)
            );

        rb.linearVelocity = moveDirection * moveSpeed;
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (hasHit) return;

        EnemyHealth enemy =
            other.GetComponentInParent<EnemyHealth>();

        if (enemy == null) return;

        hasHit = true;

        enemy.TakeDamage(damage);

        Destroy(gameObject);
    }
}
