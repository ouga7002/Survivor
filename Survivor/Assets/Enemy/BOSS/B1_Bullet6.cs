
using UnityEngine;

public class B1_Bullet6 : MonoBehaviour
{
    [Header("弾の設定")]
    public float moveSpeed = 5f;
    public float damage = 1f;

    [Header("画面外での消滅")]
    public float outOfScreenDestroyTime = 3f;

    private Rigidbody2D rb;
    private Vector2 moveDirection;

    private Camera mainCamera;
    private float outOfScreenTimer = 0f;
    private bool isOutOfScreen = false;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        mainCamera = Camera.main;
    }

    public void Initialize(Vector2 direction)
    {
        moveDirection = direction.normalized;

        if (rb != null)
        {
            rb.linearVelocity = moveDirection * moveSpeed;
        }

        float angle = Mathf.Atan2(moveDirection.y, moveDirection.x)
              * Mathf.Rad2Deg;

        transform.rotation = Quaternion.Euler(0f, 0f, angle + 90f);
    }

    void FixedUpdate()
    {
        if (rb != null)
        {
            rb.linearVelocity = moveDirection * moveSpeed;
        }
    }

    void Update()
    {
        if (mainCamera == null)
        {
            mainCamera = Camera.main;
        }

        if (mainCamera == null)
        {
            return;
        }

        Vector3 viewportPosition =
            mainCamera.WorldToViewportPoint(transform.position);

        bool outside =
            viewportPosition.x < 0f ||
            viewportPosition.x > 1f ||
            viewportPosition.y < 0f ||
            viewportPosition.y > 1f;

        if (outside)
        {
            isOutOfScreen = true;
        }

        if (isOutOfScreen)
        {
            outOfScreenTimer += Time.deltaTime;

            if (outOfScreenTimer >= outOfScreenDestroyTime)
            {
                Destroy(gameObject);
            }
        }
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            PlayerStatus playerStatus =
                collision.GetComponent<PlayerStatus>();

            if (playerStatus != null)
            {
                playerStatus.TakeDamage(damage);
            }

            Destroy(gameObject);
        }
    }
}
