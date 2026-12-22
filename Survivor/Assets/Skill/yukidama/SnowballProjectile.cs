
using UnityEngine;

public class SnowballProjectile : MonoBehaviour, ISkillUnlockable
{
    [Header("ガチャ設定")]
    [SerializeField] private string skillId = "snowball";
    [SerializeField] private bool isUnlocked = false;

    [Header("スキル発動設定")]
    [SerializeField] private GameObject snowballPrefab;
    [SerializeField] private float attackInterval = 5f;
    [SerializeField] private int spawnCount = 1;

    [Header("雪玉移動設定")]
    [SerializeField] private float moveSpeed = 14f;
    [SerializeField] private float duration = 5f;
    [SerializeField] private string enemyTag = "Enemy";

    [Header("吹き飛ばし設定")]
    [SerializeField] private float knockbackSpeed = 35f;
    [SerializeField] private float offScreenMargin = 0.15f;

    [Header("着弾アニメーション設定")]
    [SerializeField] private Animator animator;
    [SerializeField] private Collider2D hitCollider;
    [SerializeField] private string hitStateName = "Snowball_Hit";
    [SerializeField] private float fallbackDestroyDelay = 0.5f;

    private float spawnTimer;
    private float lifeTimer;

    private Vector2 moveDirection;

    private bool isProjectile;
    private bool hasHit;

    private Camera mainCamera;

    public string SkillId => skillId;

    private void Start()
    {
        mainCamera = Camera.main;

        if (isProjectile)
        {
            animator = GetComponent<Animator>();
            hitCollider = GetComponent<Collider2D>();

            if (animator != null)
                animator.enabled = false;

            return;
        }

        spawnTimer = 0f;
    }

    private void Update()
    {
        if (isProjectile)
        {
            UpdateProjectile();
            return;
        }

        if (!isUnlocked)
            return;

        spawnTimer += Time.deltaTime;

        if (spawnTimer >= attackInterval)
        {
            spawnTimer = 0f;
            SpawnSnowballs();
        }
    }

    // ガチャ解放
    public void SetSkillUnlocked(bool unlocked)
    {
        isUnlocked = unlocked;

        if (!unlocked)
            spawnTimer = 0f;
    }

    // 雪玉生成
    private void SpawnSnowballs()
    {
        if (snowballPrefab == null)
        {
            Debug.LogWarning("SnowballPrefabが設定されていません。");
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
                    hitStateName,
                    fallbackDestroyDelay
                );
            }
        }
    }

    // 雪玉初期化
    public void InitializeProjectile(
        float speed,
        float lifeDuration,
        float knockback,
        float margin,
        string targetTag,
        string animationState,
        float destroyDelay)
    {
        isProjectile = true;

        moveSpeed = speed;
        duration = lifeDuration;
        knockbackSpeed = knockback;
        offScreenMargin = margin;
        enemyTag = targetTag;

        hitStateName = animationState;
        fallbackDestroyDelay = destroyDelay;

        animator = GetComponent<Animator>();
        hitCollider = GetComponent<Collider2D>();

        mainCamera = Camera.main;

        // 発射時点で最も近いEnemyの方向を取得
        GameObject target = FindNearestEnemy();

        if (target == null)
        {
            Destroy(gameObject);
            return;
        }

        moveDirection = (
            (Vector2)target.transform.position -
            (Vector2)transform.position
        ).normalized;

        // 発射方向に雪玉を向ける
        float angle = Mathf.Atan2(
            moveDirection.y,
            moveDirection.x
        ) * Mathf.Rad2Deg;

        transform.rotation = Quaternion.Euler(0f, 0f, angle);
    }

    // 最も近いEnemyを探す
    private GameObject FindNearestEnemy()
    {
        GameObject[] enemies =
            GameObject.FindGameObjectsWithTag(enemyTag);

        GameObject nearestEnemy = null;
        float nearestDistance = Mathf.Infinity;

        foreach (GameObject enemy in enemies)
        {
            if (enemy == null)
                continue;

            float distance = Vector2.Distance(
                transform.position,
                enemy.transform.position
            );

            if (distance < nearestDistance)
            {
                nearestDistance = distance;
                nearestEnemy = enemy;
            }
        }

        return nearestEnemy;
    }

    // 雪玉の移動
    private void UpdateProjectile()
    {
        if (hasHit)
            return;

        lifeTimer += Time.deltaTime;

        if (lifeTimer >= duration)
        {
            Destroy(gameObject);
            return;
        }

        // 発射時に決めた方向へ一直線に移動
        transform.position +=
            (Vector3)(moveDirection * moveSpeed * Time.deltaTime);
    }

    // Enemyに命中
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!isProjectile || hasHit)
            return;

        if (!other.CompareTag(enemyTag))
            return;

        // 二重ヒット防止
        hasHit = true;

        // 雪玉の移動と当たり判定を停止
        if (hitCollider != null)
            hitCollider.enabled = false;

        // Enemyを吹き飛ばす
        KnockbackOffScreen(other.transform);

        // 命中した瞬間にアニメーション再生
        PlayHitAnimationAndDestroy();
    }

    // 着弾アニメーション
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

        float clipLength = GetCurrentClipLength();

        Destroy(gameObject, clipLength);
    }

    private float GetCurrentClipLength()
    {
        AnimatorStateInfo stateInfo =
            animator.GetCurrentAnimatorStateInfo(0);

        if (stateInfo.length > 0f)
            return stateInfo.length;

        return fallbackDestroyDelay;
    }

    // Enemyを画面外まで吹き飛ばす
    private void KnockbackOffScreen(Transform enemyTransform)
    {
        SnowballKnockbackReceiver receiver =
            enemyTransform.GetComponent<SnowballKnockbackReceiver>();

        if (receiver == null)
        {
            receiver = enemyTransform.gameObject
                .AddComponent<SnowballKnockbackReceiver>();
        }

        receiver.Launch(
            moveDirection,
            knockbackSpeed,
            offScreenMargin,
            mainCamera
        );
    }
}
