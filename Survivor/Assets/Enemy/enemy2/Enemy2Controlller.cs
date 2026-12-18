
using UnityEngine;

public class Enemy2Controller : MonoBehaviour
{
    public float moveSpeed;
    public int Spd;

    private Transform target;
    private Rigidbody2D rb;
    private SpriteRenderer spriteRenderer;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        spriteRenderer = GetComponent<SpriteRenderer>();

        int Spd = Random.Range(1, 4);
        moveSpeed = Spd;
    }

    void FixedUpdate()
    {
        //ノックバック
        KnockbackReceiver knockback =
            GetComponent<KnockbackReceiver>();

        if (knockback != null && knockback.IsKnockedBack())
        {
            return;
        }
        //

        // PlayerとPetのうち、近い方をターゲットにする
        GameObject playerObject = GameObject.FindGameObjectWithTag("Player");
        GameObject petObject = GameObject.FindGameObjectWithTag("Pet");

        target = null;

        if (playerObject != null && petObject != null)
        {
            float playerDistance =
                Vector2.Distance(rb.position, playerObject.transform.position);

            float petDistance =
                Vector2.Distance(rb.position, petObject.transform.position);

            target = playerDistance <= petDistance
                ? playerObject.transform
                : petObject.transform;
        }
        else if (playerObject != null)
        {
            target = playerObject.transform;
        }
        else if (petObject != null)
        {
            target = petObject.transform;
        }

        if (target == null)
        {
            rb.linearVelocity = Vector2.zero;
            return;
        }

        Vector2 direction = ((Vector2)target.position - rb.position).normalized;
        rb.linearVelocity = direction * moveSpeed;

        // 左右の移動方向に合わせてスプライトを反転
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
}
