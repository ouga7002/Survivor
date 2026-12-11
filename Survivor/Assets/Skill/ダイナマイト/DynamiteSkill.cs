
using UnityEngine;
using System.Collections;

public class DynamiteSkill : MonoBehaviour, ISkillUnlockable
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

    [Header("スキル状態")]
    public bool isUnlocked = false;

    private Coroutine throwCoroutine;

    public string SkillId => "dynamite";

    public void SetSkillUnlocked(bool unlocked)
    {
        isUnlocked = unlocked;

        if (isUnlocked)
        {
            if (throwCoroutine == null && isActiveAndEnabled)
            {
                throwCoroutine = StartCoroutine(ThrowRoutine());
            }
        }
        else
        {
            if (throwCoroutine != null)
            {
                StopCoroutine(throwCoroutine);
                throwCoroutine = null;
            }
        }
    }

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

        if (isUnlocked && throwCoroutine == null)
        {
            throwCoroutine = StartCoroutine(ThrowRoutine());
        }
    }

    private IEnumerator ThrowRoutine()
    {
        while (isUnlocked)
        {
            // 5秒待ってから投げる
            yield return new WaitForSeconds(throwInterval);

            if (!isUnlocked)
                break;

            ThrowDynamite();
        }

        throwCoroutine = null;
    }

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

        // AimCursorが管理している方向を直接取得
        Vector2 direction = aimCursor.AimDirection.normalized;

        if (direction.sqrMagnitude < 0.001f)
        {
            direction = Vector2.right;
        }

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
            Debug.LogError("DynamiteProjectileがPrefabにありません！");
            Destroy(dynamite);
        }

        Debug.Log("ダイナマイト投擲方向：" + direction);
    }

    private void OnDisable()
    {
        if (throwCoroutine != null)
        {
            StopCoroutine(throwCoroutine);
            throwCoroutine = null;
        }
    }
}
