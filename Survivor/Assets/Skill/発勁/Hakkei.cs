
using UnityEngine;

public class Hakkei : MonoBehaviour, ISkillUnlockable, ILevelableSkill
{
    public string SkillId => "hakkei";

    // ==============================
    // レベル設定
    // ==============================

    [Header("スキルレベル設定")]
    [SerializeField] private int maxLevel = 3;

    private int currentLevel = 0;

    public int CurrentLevel => currentLevel;
    public int MaxLevel => maxLevel;

    // ==============================
    // 参照設定
    // ==============================

    [Header("参照設定")]
    [SerializeField] private Transform player;
    [SerializeField] private Transform aimCursor;

    // ==============================
    // 衝撃波設定
    // ==============================

    [Header("衝撃波設定")]
    [SerializeField] private GameObject shockwavePrefab;

    [SerializeField] private float spawnDistance = 1.5f;

    [SerializeField] private float projectileSpeed = 12f;

    [SerializeField] private float projectileLifetime = 2f;

    [Tooltip("衝撃波の基本サイズ X")]
    [SerializeField] private float projectileScaleX = 2f;

    [Tooltip("衝撃波のレベル1のサイズ Y")]
    [SerializeField] private float projectileScaleY = 4f;

    // ==============================
    // 攻撃設定
    // ==============================

    [Header("攻撃設定")]
    [SerializeField] private int damage = 1;

    [SerializeField] private float knockbackForce = 15f;

    [SerializeField] private float knockbackDuration = 0.25f;

    // ==============================
    // クールタイム
    // ==============================

    [Header("クールタイム")]
    [SerializeField] private float cooldown = 5f;

    // ==============================
    // 内部変数
    // ==============================

    private bool isUnlocked = false;

    private float nextUseTime = 0f;

    // ==============================
    // 初期設定
    // ==============================

    private void Start()
    {
        maxLevel = Mathf.Max(1, maxLevel);

        // プレイヤーを取得
        if (player == null)
        {
            GameObject playerObject =
                GameObject.FindGameObjectWithTag("Player");

            if (playerObject != null)
                player = playerObject.transform;
        }

        // 照準カーソルを取得
        if (aimCursor == null)
        {
            GameObject cursorObject =
                GameObject.Find("AimCursor");

            if (cursorObject != null)
                aimCursor = cursorObject.transform;
        }
    }

    // ==============================
    // 更新処理
    // ==============================

    private void Update()
    {
        if (!isUnlocked)
            return;

        if (Time.time < nextUseTime)
            return;

        if (player == null || aimCursor == null)
            return;

        if (shockwavePrefab == null)
            return;

        UseHakkei();

        nextUseTime = Time.time + cooldown;
    }

    // ==============================
    // ガチャによる解放
    // ==============================

    public void SetSkillUnlocked(bool unlocked)
    {
        isUnlocked = unlocked;

        if (unlocked)
        {
            if (currentLevel == 0)
            {
                currentLevel = 1;
            }

            nextUseTime = Time.time;
        }
        else
        {
            currentLevel = 0;
        }

        Debug.Log(
            unlocked
                ? $"発勁スキルを獲得！ Lv.{currentLevel}"
                : "発勁スキルを未獲得状態にしました"
        );
    }

    // ==============================
    // 発勁を発射
    // ==============================

    private void UseHakkei()
    {
        Vector2 direction =
            ((Vector2)aimCursor.position -
             (Vector2)player.position).normalized;

        if (direction == Vector2.zero)
            return;

        // プレイヤーの前方に生成
        Vector3 spawnPosition =
            player.position +
            (Vector3)(direction * spawnDistance);

        // 衝撃波の向きを照準方向に合わせる
        float angle =
            Mathf.Atan2(direction.y, direction.x) *
            Mathf.Rad2Deg;

        Quaternion rotation =
            Quaternion.Euler(0f, 0f, angle);

        GameObject projectile = Instantiate(
            shockwavePrefab,
            spawnPosition,
            rotation
        );

        // レベルに応じてサイズを変更
        float scaleY =
            projectileScaleY * Mathf.Pow(2f, currentLevel - 1);

        projectile.transform.localScale =
            new Vector3(
                projectileScaleX,
                scaleY,
                1f
            );

        // 衝撃波の初期設定
        HakkeiProjectile projectileScript =
            projectile.GetComponent<HakkeiProjectile>();

        if (projectileScript != null)
        {
            projectileScript.Initialize(
                direction,
                projectileSpeed,
                projectileLifetime,
                damage,
                knockbackForce,
                knockbackDuration
            );
        }
        else
        {
            Debug.LogError(
                "衝撃波PrefabにHakkeiProjectileがありません。"
            );

            Destroy(projectile);
        }
    }

    // ==============================
    // レベルアップ
    // ==============================

    public bool LevelUp()
    {
        if (!isUnlocked)
            return false;

        if (currentLevel >= maxLevel)
            return false;

        currentLevel++;

        Debug.Log(
            $"発勁スキルがレベルアップ！ " +
            $"Lv.{currentLevel} / サイズ X:{projectileScaleX} " +
            $"Y:{projectileScaleY * Mathf.Pow(2f, currentLevel - 1)}"
        );

        return true;
    }
}
