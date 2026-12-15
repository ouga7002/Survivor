
using UnityEngine;

public class ScoreUpSkill : MonoBehaviour, ISkillUnlockable
{
    [Header("スキル設定")]
    [SerializeField] private float scoreMultiplier = 2f;

    public string SkillId => "score_up";

    private PlayerStatus playerStatus;

    void Awake()
    {
        playerStatus = GetComponent<PlayerStatus>();

        if (playerStatus == null)
        {
            Debug.LogError(
                "[ScoreUpSkill] PlayerStatusが見つかりません！"
            );
        }
    }

    public void SetSkillUnlocked(bool unlocked)
    {
        if (playerStatus == null)
        {
            playerStatus = GetComponent<PlayerStatus>();
        }

        if (playerStatus == null) return;

        if (unlocked)
        {
            // スコア倍率を上げる
            playerStatus.SetScoreMultiplier(scoreMultiplier);

            Debug.Log(
                $"スコアUPスキル獲得！ スコア倍率：{scoreMultiplier}倍"
            );
        }
        else
        {
            // スキル未獲得なら初期倍率に戻す
            playerStatus.ResetScoreMultiplier();

            Debug.Log("スコアUPスキルをリセットしました");
        }
    }
}
