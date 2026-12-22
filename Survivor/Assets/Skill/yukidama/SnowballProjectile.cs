
using UnityEngine;

public class SnowballProjectile : MonoBehaviour, ISkillUnlockable
{
    [Header("ガチャ設定")]
    [SerializeField] private string skillId = "snowball";
    [SerializeField] private bool isUnlocked = false;

    [Header("スキル発動設定")]
    [SerializeField] private GameObject snowballPrefab;
    [SerializeField] private float attackInterval = 5.0f;
    [SerializeField] private int spawnCount = 1;

    [Header("移動・持続設定")]
    [SerializeField] private float moveSpeed = 14.0f;
    [SerializeField] private float duration = 5.0f;

    [Header("吹き飛ばし設定")]
    [SerializeField] private float knockbackSpeed = 35.0f;
    [SerializeField] private float offScreenMargin = 0.15f;
    [SerializeField] private string enemyTag = "Enemy";

    [Header("着弾アニメーション設定")]
    [SerializeField] private Animator animator;
    [SerializeField] private Collider2D hitCollider;
    [SerializeField] private string hitStateName = "Snowball_Hit";
    [SerializeField] private float fallbackDestroyDelay = 0.25f;
    [SerializeField] private bool stopMoveOnHit = true;

    private float spawnTimer;
    private Vector2 moveDirection;
    private float lifeTimer;
    private bool hasHit;
    private Camera mainCamera;

    private bool isProjectile;

    public string SkillId => skillId;

    private void Start()
    {
        mainCamera = Camera.main;

        // 生成された雪玉の場合
        if (isProjectile)
        {
            if (animator != null)
                animator.enabled = false;

            if (moveDirection.sqrMagnitude < 0.001f)
                PickRandomDirection();

            return;
        }

        spawnTimer = 0f;
    }

    private void Update()
    {
        // 雪玉本体の移動処理
        if (isProjectile)
        {
            UpdateProjectile();
            return;
        }

        // ガチャ未取得なら発動しない
        if (!isUnlocked)
            return;

        spawnTimer += Time.deltaTime;

        if (spawnTimer >= attackInterval)
        {
            spawnTimer = 0f;
            SpawnSnowballs();
        }
    }

    // -------------------------
    // ガチャ対応
    // -------------------------

    public void SetSkillUnlocked(bool unlocked)
    {
        isUnlocked = unlocked;

        if (!unlocked)
        {
            spawnTimer = 0f;
        }
    }

    // -------------------------
    // 雪玉生成
    // -------------------------

    private void SpawnSnowballs()
    {
        if (snowballPrefab == null)
        {
            Debug.LogWarning("SnowballProjectile：SnowballPrefabが設定されていません。");
            return;
        }

        for (int i = 0; i < spawnCount; i++)
        {
            GameObject snowball = Instantiate(
                snowballPrefab,
                transform.position,
                Quaternion.identity
            );

            SnowballProjectile projectile =
                snowball.GetComponent<SnowballProjectile>();

            if (projectile != null)
            {
                projectile.InitializeProjectile(
                    moveSpeed,
                    duration,
                    knockbackSpeed,
                    offScreenMargin,
                    enemyTag,
                    animator,
                    hitCollider,
                    hitStateName,
                    fallbackDestroyDelay,
                    stopMoveOnHit
                );
            }
        }
    }

    // -------------------------
    // 弾の初期化
    // -------------------------

    public void InitializeProjectile(
        float speed,
        float lifeDuration,
        float knockback,
        float margin,
        string targetTag,
        Animator hitAnimator,
        Collider2D projectileCollider,
        string animationState,
        float destroyDelay,
        bool stopOnHit)
    {
        isProjectile = true;

        moveSpeed = speed;
        duration = lifeDuration;
        knockbackSpeed = knockback;
        offScreenMargin = margin;
        enemyTag = targetTag;

        hitStateName = animationState;
        fallbackDestroyDelay = destroyDelay;
        stopMoveOnHit = stopOnHit;

        // AnimatorとColliderはPrefab自身のものを使用
        if (animator == null)
            animator = GetComponent<Animator>();

        if (hitCollider == null)
            hitCollider = GetComponent<Collider2D>();

        mainCamera = Camera.main;

        PickRandomDirection();
    }

    private void UpdateProjectile()
    {
        if (hasHit && stopMoveOnHit)
            return;

        float dt = Time.deltaTime;
        lifeTimer += dt;

        if (!hasHit && lifeTimer >= duration)
        {
            Destroy(gameObject);
            return;
        }

        transform.Translate(
            moveDirection * moveSpeed * dt,
            Space.World
        );
    }

    public void SetDirection(Vector2 direction)
    {
        if (direction.sqrMagnitude > 0.001f)
        {
            moveDirection = direction.normalized;
            UpdateRotation();
        }
    }

    private void PickRandomDirection()
    {
        float angle = Random.Range(0f, 360f) * Mathf.Deg2Rad;

        moveDirection = new Vector2(
            Mathf.Cos(angle),
            Mathf.Sin(angle)
        ).normalized;

        UpdateRotation();
    }

    private void UpdateRotation()
    {
        float angleDeg = Mathf.Atan2(
            moveDirection.y,
            moveDirection.x
        ) * Mathf.Rad2Deg;

        transform.rotation = Quaternion.Euler(0f, 0f, angleDeg);
    }

    // -------------------------
    // 敵との接触
    // -------------------------

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!isProjectile || hasHit)
            return;

        if (!other.CompareTag(enemyTag))
            return;

        hasHit = true;

        if (hitCollider != null)
            hitCollider.enabled = false;

        KnockbackOffScreen(other.transform);
        PlayHitAnimationAndDestroy();
    }

    // -------------------------
    // 着弾アニメーション
    // -------------------------

    private void PlayHitAnimationAndDestroy()
    {
        if (animator == null)
        {
            Destroy(gameObject);
            return;
        }

        animator.enabled = true;
        animator.Play(hitStateName, 0, 0f);
        animator.Update(0f);

        float clipLength = GetCurrentClipLength(
            fallbackDestroyDelay
        );

        Destroy(gameObject, clipLength);
    }

    private float GetCurrentClipLength(float fallback)
    {
        AnimatorStateInfo stateInfo =
            animator.GetCurrentAnimatorStateInfo(0);

        if (stateInfo.length > 0f)
            return stateInfo.length;

        return fallback;
    }

    // -------------------------
    // 吹き飛ばし
    // -------------------------

    private void KnockbackOffScreen(Transform enemyTransform)
    {
        Vector2 blowDirection = moveDirection;

        if (blowDirection.sqrMagnitude < 0.001f)
        {
            blowDirection = (
                (Vector2)enemyTransform.position -
                (Vector2)transform.position
            ).normalized;
        }

        SnowballKnockbackReceiver receiver =
            enemyTransform.GetComponent<SnowballKnockbackReceiver>();

        if (receiver == null)
        {
            receiver = enemyTransform.gameObject
                .AddComponent<SnowballKnockbackReceiver>();
        }

        receiver.Launch(
            blowDirection,
            knockbackSpeed,
            offScreenMargin,
            mainCamera
        );
    }
}
