
using UnityEngine;

public class SpeedUpSkill : MonoBehaviour, ISkillUnlockable, ILevelableSkill
{
    // ==============================
    // 共通スキル管理
    // ==============================

    public string SkillId => "speed_up";

    // ==============================
    // レベル設定
    // ==============================

    [Header("スキルレベル設定")]

    [SerializeField] private int maxLevel = 3;

    private int currentLevel = 0;

    public int CurrentLevel => currentLevel;
    public int MaxLevel => maxLevel;

    // ==============================
    // スキル設定
    // ==============================

    [Header("スキル設定")]

    [Tooltip("レベル1の移動速度")]
    [SerializeField] private float upgradedSpeed = 9f;

    [Tooltip("レベルアップごとの速度上昇量")]
    [SerializeField] private float speedIncreasePerLevel = 1f;

    // ==============================
    // 内部変数
    // ==============================

    private PlayerStatus playerStatus;

    // ==============================
    // 初期設定
    // ==============================

    void Awake()
    {
        playerStatus = GetComponent<PlayerStatus>();

        maxLevel = Mathf.Max(1, maxLevel);

        if (playerStatus == null)
        {
            Debug.LogError(
                "[SpeedUpSkill] PlayerStatusが見つかりません！"
            );
        }
    }

    // ==============================
    // 移動速度更新
    // ==============================

    private void UpdateSpeed()
    {
        if (playerStatus == null)
        {
            return;
        }

        // レベルに応じて移動速度を計算
        float targetSpeed =
            upgradedSpeed +
            (currentLevel - 1) * speedIncreasePerLevel;

        playerStatus.SetMoveSpeed(targetSpeed);

        Debug.Log(
            $"速度UPスキル Lv.{currentLevel} " +
            $"移動速度：{playerStatus.MoveSpeed}"
        );
    }

    // ==============================
    // スキル解放
    // ==============================

    public void SetSkillUnlocked(bool unlocked)
    {
        if (playerStatus == null)
        {
            playerStatus = GetComponent<PlayerStatus>();
        }

        if (playerStatus == null) return;

        if (unlocked)
        {
            // 初回取得時はレベル1
            if (currentLevel == 0)
            {
                currentLevel = 1;
            }

            // レベルに応じた速度を適用
            UpdateSpeed();
        }
        else
        {
            // レベルをリセット
            currentLevel = 0;

            // 初期速度に戻す
            playerStatus.ResetMoveSpeed();

            Debug.Log("速度UPスキルをリセットしました");
        }
    }

    // ==============================
    // レベルアップ
    // ==============================

    public bool LevelUp()
    {
        if (currentLevel >= maxLevel)
        {
            return false;
        }

        currentLevel++;

        // 移動速度を更新
        UpdateSpeed();

        Debug.Log(
            $"速度UPスキルがレベルアップ！ " +
            $"現在 Lv.{currentLevel}"
        );

        return true;
    }
}
