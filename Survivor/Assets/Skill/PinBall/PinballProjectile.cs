
using System.Collections.Generic;
using UnityEngine;

public class PinballProjectile : MonoBehaviour, ISkillUnlockable, ILevelableSkill
{
    [Header("ガチャ設定")]
    [SerializeField] private string skillId = "pinball";
    [SerializeField] private bool isUnlocked = false;

    [Header("レベル設定")]
    [SerializeField] private int maxLevel = 4;
    [SerializeField] private float[] moveSpeeds = { 12f, 13f, 14f, 15f };
    [SerializeField] private float[] damages = { 50f, 65f, 80f, 100f };
    [SerializeField] private float[] durations = { 8f, 9f, 10f, 12f };
    [SerializeField] private float[] damageIntervals = { 0.25f, 0.22f, 0.2f, 0.15f };

    [Header("クールタイム設定")]
    [SerializeField] private float[] cooldowns = { 8f, 7f, 6f, 5f };

    [Header("弾の生成設定")]
    [SerializeField] private GameObject projectilePrefab;
    [SerializeField] private Transform spawnPoint;

    [Header("反射対象のタグ")]
    [SerializeField]
    private string[] reflectTags =
    {
        "Enemy",
        "Player",
        "Boss"
    };

    [Header("反射設定")]
    [SerializeField] private float screenMargin = 0.05f;
    [SerializeField] private float reflectOffset = 0.05f;

    private int currentLevel = 0;
    private float spawnTimer;
    private bool isProjectileActive;

    private readonly Dictionary<Transform, float> hitTimers
        = new Dictionary<Transform, float>();

    private readonly HashSet<Collider2D> touchingTargets
        = new HashSet<Collider2D>();

    private Vector2 moveDirection;
    private float lifeTimer;
    private Camera mainCamera;
    private bool isProjectile;

    // 弾から発射元へ通知するための参照
    private PinballProjectile owner;

    private bool hasNotifiedOwner;

    public string SkillId => skillId;
    public int CurrentLevel => currentLevel;
    public int MaxLevel => maxLevel;

    private float MoveSpeed => GetLevelValue(moveSpeeds, 12f);
    private float Damage => GetLevelValue(damages, 50f);
    private float Duration => GetLevelValue(durations, 8f);
    private float DamageInterval =>
        GetLevelValue(damageIntervals, 0.25f);

    private float Cooldown =>
        GetLevelValue(cooldowns, 8f);

    [Header("弾専用設定（生成時に自動上書き）")]
    [SerializeField] private float projectileMoveSpeed = 12f;
    [SerializeField] private float projectileDamage = 50f;
    [SerializeField] private float projectileDuration = 8f;
    [SerializeField] private float projectileDamageInterval = 0.25f;

    // -------------------------
    // 初期化
    // -------------------------

    private void Awake()
    {
        mainCamera = Camera.main;

        if (!isProjectile && !isUnlocked)
        {
            currentLevel = 0;
        }
    }

    private void Start()
    {
        if (isProjectile)
        {
            PickRandomDirection();
            return;
        }

        UpdateSkillState();
    }

    private void Update()
    {
        // 弾本体の処理
        if (isProjectile)
        {
            UpdateProjectile();
            return;
        }

        if (!isUnlocked || currentLevel <= 0)
            return;

        // まだ弾が存在している間は次を発射しない
        if (isProjectileActive)
            return;

        // 弾が消滅した後にクールタイムを計測
        spawnTimer += Time.deltaTime;

        if (spawnTimer >= Cooldown)
        {
            SpawnProjectile();
        }
    }

    // -------------------------
    // ガチャ対応
    // -------------------------

    public void SetSkillUnlocked(bool unlocked)
    {
        isUnlocked = unlocked;

        if (unlocked)
        {
            if (currentLevel <= 0)
                currentLevel = 1;
        }
        else
        {
            currentLevel = 0;
            spawnTimer = 0f;
        }

        UpdateSkillState();
    }

    // -------------------------
    // レベルアップ
    // -------------------------

    public bool LevelUp()
    {
        if (!isUnlocked || currentLevel >= maxLevel)
            return false;

        currentLevel++;

        UpdateSkillState();

        return true;
    }

    private void UpdateSkillState()
    {
        // 初回発射・レベルアップ後はすぐ発射可能
        // ただし、すでに弾が存在している場合は消滅を待つ
        if (!isProjectileActive)
        {
            spawnTimer = Cooldown;
        }
    }

    private float GetLevelValue(float[] values, float fallback)
    {
        if (values == null || values.Length == 0)
            return fallback;

        int index = Mathf.Clamp(
            currentLevel - 1,
            0,
            values.Length - 1
        );

        return values[index];
    }

    // -------------------------
    // 弾の生成
    // -------------------------

    private void SpawnProjectile()
    {
        if (projectilePrefab == null)
        {
            Debug.LogWarning(
                "PinballProjectile：弾のPrefabが設定されていません。"
            );
            return;
        }

        Vector3 spawnPosition = spawnPoint != null
            ? spawnPoint.position
            : transform.position;

        GameObject projectile = Instantiate(
            projectilePrefab,
            spawnPosition,
            Quaternion.identity
        );

        PinballProjectile projectileScript =
            projectile.GetComponent<PinballProjectile>();

        if (projectileScript != null)
        {
            // 発射中フラグを有効化
            isProjectileActive = true;
            spawnTimer = 0f;

            projectileScript.InitializeProjectile(
                MoveSpeed,
                Damage,
                Duration,
                DamageInterval,
                screenMargin,
                reflectOffset,
                reflectTags,
                this
            );
        }
        else
        {
            Debug.LogWarning(
                "PinballProjectile：弾PrefabにPinballProjectileがありません。"
            );

            Destroy(projectile);
        }
    }

    // -------------------------
    // 弾の消滅通知
    // -------------------------

    private void OnProjectileDestroyed()
    {
        if (!isProjectileActive)
            return;

        // 弾が消えたので次のクールタイムを開始
        isProjectileActive = false;
        spawnTimer = 0f;
    }

    // -------------------------
    // 弾の初期化
    // -------------------------

    public void InitializeProjectile(
        float speed,
        float attackDamage,
        float lifeDuration,
        float hitInterval,
        float margin,
        float offset,
        string[] tags,
        PinballProjectile projectileOwner)
    {
        isProjectile = true;

        projectileMoveSpeed = speed;
        projectileDamage = attackDamage;
        projectileDuration = lifeDuration;
        projectileDamageInterval = hitInterval;

        screenMargin = margin;
        reflectOffset = offset;
        reflectTags = tags;

        owner = projectileOwner;
        hasNotifiedOwner = false;

        mainCamera = Camera.main;
        lifeTimer = 0f;

        hitTimers.Clear();
        touchingTargets.Clear();

        PickRandomDirection();
    }

    // -------------------------
    // 弾の移動
    // -------------------------

    private void UpdateProjectile()
    {
        float dt = Time.deltaTime;

        lifeTimer += dt;

        if (lifeTimer >= projectileDuration)
        {
            Destroy(gameObject);
            return;
        }

        transform.Translate(
            moveDirection * projectileMoveSpeed * dt
        );

        KeepInsideCamera();
    }

    private void PickRandomDirection()
    {
        float angle =
            Random.Range(0f, 360f) * Mathf.Deg2Rad;

        moveDirection = new Vector2(
            Mathf.Cos(angle),
            Mathf.Sin(angle)
        ).normalized;
    }

    // -------------------------
    // 画面内反射
    // -------------------------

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

    // -------------------------
    // 接触・反射・ダメージ
    // -------------------------

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!isProjectile)
            return;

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

        if (!other.CompareTag("Player"))
        {
            Transform target = other.transform;

            if (!hitTimers.TryGetValue(
                target,
                out float nextHitTime
            ) || Time.time >= nextHitTime)
            {
                other.SendMessageUpwards(
                    "TakeDamage",
                    projectileDamage,
                    SendMessageOptions.DontRequireReceiver
                );

                hitTimers[target] =
                    Time.time + projectileDamageInterval;
            }
        }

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

    // -------------------------
    // オブジェクト消滅時
    // -------------------------

    private void OnDestroy()
    {
        // 弾が消えたことを発射元へ通知
        if (isProjectile && owner != null && !hasNotifiedOwner)
        {
            hasNotifiedOwner = true;
            owner.OnProjectileDestroyed();
        }
    }

    // -------------------------
    // デバッグ表示
    // -------------------------

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;

        Gizmos.DrawWireSphere(
            transform.position,
            0.3f
        );
    }
}
