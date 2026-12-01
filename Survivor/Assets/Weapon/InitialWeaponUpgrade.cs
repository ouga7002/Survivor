
using UnityEngine;

public class InitialWeaponUpgrade : MonoBehaviour, ISkillUnlockable
{
    public string SkillId => "initial_weapon_upgrade";

    private WeaponInitializer weaponInitializer;

    void Awake()
    {
        weaponInitializer = GetComponent<WeaponInitializer>();
    }

    public void SetSkillUnlocked(bool unlocked)
    {
        if (weaponInitializer == null)
        {
            Debug.LogError("WeaponInitializerが見つかりません！");
            return;
        }

        if (unlocked)
        {
            weaponInitializer.ApplyUpgrade();
            Debug.Log("初期武器が強化されました！");
        }
        else
        {
            weaponInitializer.ResetUpgrade();
        }
    }
}
