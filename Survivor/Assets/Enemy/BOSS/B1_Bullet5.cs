using UnityEngine;

public class B1_Bullet5 : MonoBehaviour
{
    [Header("弾の設定")]
    public float moveSpeed = 5f;
    public float splitTime = 3f;

    [Header("分裂弾")]
    public GameObject splitBulletPrefab;

    private Rigidbody2D rb;
    private EnemyHealth enemyHealth;

    private Vector2 moveDirection;
    private float timer = 0f;

    private bool hasSplit = false;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        enemyHealth = GetComponent<EnemyHealth>();
    }

    public void Initialize(Vector2 direction)
    {
        moveDirection = direction.normalized;

        if (rb != null)
        {
            rb.linearVelocity = moveDirection * moveSpeed;
        }
    }

    void Update()
    {
        timer += Time.deltaTime;

        // 3秒経過で分裂
        if (timer >= splitTime)
        {
            Split();
        }
    }

    void FixedUpdate()
    {
        if (rb != null)
        {
            rb.linearVelocity = moveDirection * moveSpeed;
        }
    }

    // HPが0になって無効化された場合も分裂
    void OnDisable()
    {
        if (enemyHealth != null &&
            enemyHealth.CurrentHP <= 0 &&
            !hasSplit)
        {
            SplitBullets();
        }
    }

    // 分裂処理
    public void Split()
    {
        if (hasSplit)
        {
            return;
        }

        hasSplit = true;

        SplitBullets();

        Destroy(gameObject);
    }

    // 4方向に弾を生成
    void SplitBullets()
    {
        if (hasSplit && !gameObject.activeInHierarchy)
        {
            // 無効化時の分裂処理は許可
        }

        if (splitBulletPrefab != null)
        {
            for (int i = 0; i < 4; i++)
            {
                float angle = i * 90f;

                Vector2 direction = new Vector2(
                    Mathf.Cos(angle * Mathf.Deg2Rad),
                    Mathf.Sin(angle * Mathf.Deg2Rad)
                );

                GameObject bullet = Instantiate(
                    splitBulletPrefab,
                    transform.position,
                    Quaternion.identity
                );

                B1_Bullet6 bulletScript =
                    bullet.GetComponent<B1_Bullet6>();

                if (bulletScript != null)
                {
                    bulletScript.Initialize(direction);
                }
            }
        }
    }
}

