
using UnityEngine;

public class SpeedUpSkill : MonoBehaviour, ISkillUnlockable
{
    [Header("スキル設定")]
    [SerializeField] private float upgradedSpeed = 9f;

    public string SkillId => "speed_up";

    private PlayerStatus playerStatus;

    void Awake()
    {
        playerStatus = GetComponent<PlayerStatus>();

        if (playerStatus == null)
        {
            Debug.LogError(
                "[SpeedUpSkill] PlayerStatusが見つかりません！"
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
            // 移動速度を9にする
            playerStatus.SetMoveSpeed(upgradedSpeed);

            Debug.Log(
                $"速度UPスキル獲得！ 移動速度：{playerStatus.MoveSpeed}"
            );
        }
        else
        {
            // スキル未獲得なら初期速度に戻す
            playerStatus.ResetMoveSpeed();

            Debug.Log("速度UPスキルをリセットしました");
        }
    }
}
