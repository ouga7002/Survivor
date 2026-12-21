
using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class LightningSkill : MonoBehaviour, ISkillUnlockable, ILevelableSkill
{
    // ==============================
    // 共通スキル管理
    // ==============================

    public string SkillId => "lightning";

    [Header("スキルレベル設定")]
    [SerializeField] private int maxLevel = 3;

    private int currentLevel = 0;

    public int CurrentLevel => currentLevel;
    public int MaxLevel => maxLevel;

    // ==============================
    // 雷撃設定
    // ==============================

    [Header("雷撃設定")]

    [SerializeField] private GameObject lightningPrefab;

    [SerializeField] private float baseLightningAtk = 20f;

    [SerializeField] private float attackInterval = 4.0f;

    [SerializeField] private float displayDuration = 0.5f;

    [SerializeField] private float attackRadius = 2.5f;

    // ==============================
    // 連続発射設定
    // ==============================

    [Header("連続発射設定")]

    [Tooltip("追加の雷撃を発射する間隔")]
    [SerializeField] private float additionalShotInterval = 0.5f;

    // ==============================
    // 内部変数
    // ==============================

    public bool isUnlocked = false;

    private float timer = 0f;

    private PlayerStatus playerStatus;

    private Coroutine lightningCoroutine;

    // ==============================
    // 初期設定
    // ==============================

    void Start()
    {
        playerStatus = GetComponent<PlayerStatus>();

        timer = 0f;

        maxLevel = Mathf.Max(1, maxLevel);
    }

    // ==============================
    // 更新処理
    // ==============================

    void Update()
    {
        if (!isUnlocked) return;

        if (lightningPrefab == null) return;

        // 連続発射中は次の攻撃を開始しない
        if (lightningCoroutine != null) return;

        timer += Time.deltaTime;

        if (timer >= attackInterval)
        {
            timer = 0f;

            lightningCoroutine =
                StartCoroutine(StrikeLightningSequence());
        }
    }

    // ==============================
    // 雷撃連続発射
    // ==============================

    IEnumerator StrikeLightningSequence()
    {
        // レベルに応じた発射数
        int shotCount = currentLevel;

        shotCount = Mathf.Clamp(
            shotCount,
            1,
            maxLevel
        );

        // 今回の攻撃で使用済みの敵
        HashSet<EnemyHealth> attackedEnemies =
            new HashSet<EnemyHealth>();

        for (int i = 0; i < shotCount; i++)
        {
            if (!isUnlocked) break;

            // 使用済みの敵を除外して別の敵を検知
            EnemyHealth target =
                FindRandomEnemy(attackedEnemies);

            // 攻撃対象がいない場合は終了
            if (target == null)
            {
                break;
            }

            // 今回の敵を使用済みにする
            attackedEnemies.Add(target);

            // 雷撃攻撃
            StrikeLightning(target);

            // 最後の1発でなければ0.5秒待機
            if (i < shotCount - 1)
            {
                yield return new WaitForSeconds(
                    additionalShotInterval
                );
            }
        }

        lightningCoroutine = null;
    }

    // ==============================
    // ランダムに敵を検知
    // ==============================

    EnemyHealth FindRandomEnemy(
        HashSet<EnemyHealth> excludedEnemies)
    {
        // シーン内の敵を取得
        EnemyHealth[] enemies =
            FindObjectsByType<EnemyHealth>(
                FindObjectsSortMode.None
            );

        List<EnemyHealth> availableTargets =
            new List<EnemyHealth>();

        foreach (EnemyHealth enemy in enemies)
        {
            if (enemy == null) continue;

            if (!enemy.gameObject.activeInHierarchy)
                continue;

            // すでに攻撃した敵は除外
            if (excludedEnemies.Contains(enemy))
                continue;

            availableTargets.Add(enemy);
        }

        // 攻撃できる敵がいない
        if (availableTargets.Count == 0)
        {
            return null;
        }

        // ランダムに選択
        int randomIndex =
            Random.Range(0, availableTargets.Count);

        return availableTargets[randomIndex];
    }

    // ==============================
    // 雷撃攻撃
    // ==============================

    void StrikeLightning(EnemyHealth targetEnemy)
    {
        if (lightningPrefab == null) return;

        if (targetEnemy == null) return;

        // 敵の位置に雷撃を生成
        Vector3 spawnPos =
            targetEnemy.transform.position;

        GameObject lightning = Instantiate(
            lightningPrefab,
            spawnPos,
            Quaternion.identity
        );

        // 攻撃力計算
        float totalAtk = baseLightningAtk;

        if (playerStatus != null)
        {
            totalAtk += playerStatus.CurrentAtk;
        }

        // 雷撃範囲内の敵を検索
        Collider2D[] hitColliders =
            Physics2D.OverlapCircleAll(
                spawnPos,
                attackRadius
            );

        // 複数Colliderによる重複ダメージを防止
        HashSet<EnemyHealth> damagedEnemies =
            new HashSet<EnemyHealth>();

        foreach (Collider2D hit in hitColliders)
        {
            if (hit == null) continue;

            // Colliderの親にEnemyHealthがある場合も取得
            EnemyHealth enemyHealth =
                hit.GetComponentInParent<EnemyHealth>();

            if (enemyHealth == null) continue;

            if (damagedEnemies.Contains(enemyHealth))
                continue;

            damagedEnemies.Add(enemyHealth);

            enemyHealth.TakeDamage(totalAtk);
        }

        // 雷エフェクト削除
        Destroy(lightning, displayDuration);
    }

    // ==============================
    // スキル解放
    // ==============================

    public void SetSkillUnlocked(bool unlocked)
    {
        isUnlocked = unlocked;

        if (unlocked)
        {
            // 初回取得時はレベル1
            if (currentLevel == 0)
            {
                currentLevel = 1;
            }

            timer = 0f;
        }
        else
        {
            currentLevel = 0;

            timer = 0f;

            // 連続発射を停止
            if (lightningCoroutine != null)
            {
                StopCoroutine(lightningCoroutine);

                lightningCoroutine = null;
            }
        }

        Debug.Log(
            unlocked
                ? $"雷撃スキルを獲得！ Lv.{currentLevel}"
                : "雷撃スキルを未獲得状態にしました"
        );
    }

    // ==============================
    // レベルアップ
    // ==============================

    public bool LevelUp()
    {
        if (!isUnlocked) return false;

        if (currentLevel >= maxLevel)
            return false;

        currentLevel++;

        Debug.Log(
            $"雷撃スキルがレベルアップ！ " +
            $"現在 Lv.{currentLevel} / 雷撃数：{currentLevel}発"
        );

        return true;
    }
}
