using UnityEngine;

public class PhoenixBlessingSkill : MonoBehaviour, ISkillUnlockable
{
    private PlayerStatus playerStatus;
    private bool hasUnlocked = false;

    public string SkillId => "phoenix_blessing";

    void Awake()
    {
        playerStatus = GetComponent<PlayerStatus>();
    }

    public void SetSkillUnlocked(bool unlocked)
    {
        if (!unlocked || hasUnlocked)
        {
            return;
        }

        if (playerStatus == null)
        {
            Debug.LogError("PlayerStatusが見つかりません", gameObject);
            return;
        }

        playerStatus.UnlockPhoenixBlessing();

        hasUnlocked = true;

        Debug.Log("不死鳥の祝福を取得しました！");
    }
}
