
using UnityEngine;

public class Enemy1Controller : MonoBehaviour
{
    public float moveSpeed = 2;

    private Transform target;
    private Rigidbody2D rb;
    private SpriteRenderer spriteRenderer;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    void FixedUpdate()
    {
        // ノックバック
        KnockbackReceiver knockback =
            GetComponent<KnockbackReceiver>();

        if (knockback != null && knockback.IsKnockedBack())
        {
            return;
        }
        //

        // 追跡対象を更新
        FindClosestTarget();

        if (target == null)
        {
            rb.linearVelocity = Vector2.zero;
            return;
        }

        Vector2 direction =
            ((Vector2)target.position - rb.position).normalized;

        rb.linearVelocity = direction * moveSpeed;

        // 左右の移動方向に合わせてスプライトを反転
        if (spriteRenderer != null)
        {
            if (direction.x > 0.01f)
            {
                spriteRenderer.flipX = true;
            }
            else if (direction.x < -0.01f)
            {
                spriteRenderer.flipX = false;
            }
        }
    }

    // 最も近いプレイヤー・ペットを検索
    void FindClosestTarget()
    {
        GameObject player =
            GameObject.FindGameObjectWithTag("Player");

        GameObject Pet =
            GameObject.FindGameObjectWithTag("Pet");

        target = null;

        float closestDistance = Mathf.Infinity;

        if (player != null)
        {
            float distance =
                Vector2.Distance(transform.position, player.transform.position);

            if (distance < closestDistance)
            {
                closestDistance = distance;
                target = player.transform;
            }
        }

        if (Pet != null)
        {
            float distance =
                Vector2.Distance(transform.position, Pet.transform.position);

            if (distance < closestDistance)
            {
                closestDistance = distance;
                target = Pet.transform;
            }
        }
    }
}
