using UnityEngine;

public class LifeDeathInversionSkill : MonoBehaviour, ISkillUnlockable
{
    private PlayerStatus playerStatus;

    public string SkillId => "life_death_inversion";

    void Awake()
    {
        playerStatus = GetComponent<PlayerStatus>();
    }

    // =====================================
    // スキル解放・解除
    // =====================================

    public void SetSkillUnlocked(bool unlocked)
    {
        if (playerStatus == null) return;

        playerStatus.SetLifeDeathInversion(unlocked);

        if (unlocked)
        {
            Debug.Log("生冥叛転を取得！ HPの増減が逆転します！");
        }
    }
}
