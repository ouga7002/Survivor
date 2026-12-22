
using UnityEngine;
using System.Collections;

public class DynamiteSkill : MonoBehaviour, ISkillUnlockable, ILevelableSkill
{
    [Header("Prefab設定")]
    [SerializeField] private GameObject dynamitePrefab;

    [Header("エイム設定")]
    [SerializeField] private AimCursor aimCursor;
    [SerializeField] private float spawnOffset = 0.5f;

    [Header("投擲設定")]
    [SerializeField] private float throwInterval = 5f;
    [SerializeField] private float throwSpeed = 8f;
    [SerializeField] private float fuseTime = 1.5f;

    [Header("爆発設定")]
    [SerializeField] private float explosionDamage = 30f;
    [SerializeField] private float explosionRadius = 2.5f;
    [SerializeField] private GameObject explosionEffectPrefab;
    [SerializeField] private float explosionEffectDuration = 0.8f;

    [Header("レベル設定")]
    [SerializeField] private int maxLevel = 3;

    [Header("スキル状態")]
    public bool isUnlocked = false;

    // スキルID
    public string SkillId => "dynamite";

    // レベル情報
    public int CurrentLevel { get; private set; } = 0;
    public int MaxLevel => maxLevel;

    private Coroutine throwCoroutine;

    // =========================
    // スキル解放・ロック
    // =========================

    public void SetSkillUnlocked(bool unlocked)
    {
        isUnlocked = unlocked;

        if (isUnlocked)
        {
            // 初回解放時はLv.1
            if (CurrentLevel <= 0)
            {
                CurrentLevel = 1;
            }

            StartThrowCoroutine();
        }
        else
        {
            CurrentLevel = 0;

            if (throwCoroutine != null)
            {
                StopCoroutine(throwCoroutine);
                throwCoroutine = null;
            }
        }
    }

    // =========================
    // レベルアップ
    // =========================

    public bool LevelUp()
    {
        if (!isUnlocked)
        {
            return false;
        }

        if (CurrentLevel >= MaxLevel)
        {
            Debug.Log("ダイナマイトは最大レベルです！");
            return false;
        }

        CurrentLevel++;

        Debug.Log("ダイナマイト Lv." + CurrentLevel);

        return true;
    }

    // =========================
    // 初期設定
    // =========================

    private void Start()
    {
        if (aimCursor == null)
        {
            aimCursor = FindObjectOfType<AimCursor>();
        }

        if (aimCursor == null)
        {
            Debug.LogError("【DynamiteSkill】AimCursorが見つかりません！");
        }

        if (isUnlocked)
        {
            if (CurrentLevel <= 0)
            {
                CurrentLevel = 1;
            }

            StartThrowCoroutine();
        }
    }

    private void OnEnable()
    {
        if (isUnlocked)
        {
            StartThrowCoroutine();
        }
    }

    private void OnDisable()
    {
        if (throwCoroutine != null)
        {
            StopCoroutine(throwCoroutine);
            throwCoroutine = null;
        }
    }

    // =========================
    // 投擲コルーチン
    // =========================

    private void StartThrowCoroutine()
    {
        if (throwCoroutine == null && isActiveAndEnabled)
        {
            throwCoroutine = StartCoroutine(ThrowRoutine());
        }
    }

    private IEnumerator ThrowRoutine()
    {
        while (isUnlocked)
        {
            // 投擲間隔
            yield return new WaitForSeconds(throwInterval);

            if (!isUnlocked)
            {
                break;
            }

            ThrowDynamite();
        }

        throwCoroutine = null;
    }

    // =========================
    // ダイナマイト投擲
    // =========================

    private void ThrowDynamite()
    {
        if (dynamitePrefab == null)
        {
            Debug.LogError("ダイナマイトPrefabが設定されていません！");
            return;
        }

        if (aimCursor == null)
        {
            Debug.LogError("AimCursorが取得できていません！");
            return;
        }

        // カーソル方向を取得
        Vector2 baseDirection = aimCursor.AimDirection.normalized;

        if (baseDirection.sqrMagnitude < 0.001f)
        {
            baseDirection = Vector2.right;
        }

        // Lv.1：正面
        ThrowOneDynamite(baseDirection);

        // Lv.2：右40度
        if (CurrentLevel >= 2)
        {
            Vector2 rightDirection =
                RotateDirection(baseDirection, -40f);

            ThrowOneDynamite(rightDirection);
        }

        // Lv.3：左40度
        if (CurrentLevel >= 3)
        {
            Vector2 leftDirection =
                RotateDirection(baseDirection, 40f);

            ThrowOneDynamite(leftDirection);
        }
    }

    // =========================
    // 方向を回転させる
    // =========================

    private Vector2 RotateDirection(Vector2 direction, float angle)
    {
        return Quaternion.Euler(0f, 0f, angle) * direction;
    }

    // =========================
    // 1個のダイナマイトを生成
    // =========================

    private void ThrowOneDynamite(Vector2 direction)
    {
        direction.Normalize();

        // プレイヤーの少し前から生成
        Vector3 spawnPosition =
            transform.position + (Vector3)(direction * spawnOffset);

        GameObject dynamite = Instantiate(
            dynamitePrefab,
            spawnPosition,
            Quaternion.identity
        );

        DynamiteProjectile projectile =
            dynamite.GetComponent<DynamiteProjectile>();

        if (projectile != null)
        {
            projectile.Launch(
                direction,
                throwSpeed,
                fuseTime,
                explosionDamage,
                explosionRadius,
                explosionEffectPrefab,
                explosionEffectDuration
            );
        }
        else
        {
            Debug.LogError(
                "DynamiteProjectileがPrefabにありません！"
            );

            Destroy(dynamite);
        }
    }
}
