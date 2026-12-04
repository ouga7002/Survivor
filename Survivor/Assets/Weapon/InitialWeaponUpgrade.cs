
using UnityEngine;

public class InitialWeaponUpgrade : MonoBehaviour, ISkillUnlockable
{
    public string SkillId => "initial_weapon_upgrade";

    private WeaponInitializer weaponInitializer;

    void Awake()
    {
        FindWeaponInitializer();
    }

    // WeaponInitializerを取得
    private void FindWeaponInitializer()
    {
        if (weaponInitializer != null) return;

        // 同じGameObjectから取得
        weaponInitializer = GetComponent<WeaponInitializer>();

        // 子オブジェクトから取得
        if (weaponInitializer == null)
        {
            weaponInitializer =
                GetComponentInChildren<WeaponInitializer>(true);
        }

        // 親オブジェクトから取得
        if (weaponInitializer == null)
        {
            weaponInitializer =
                GetComponentInParent<WeaponInitializer>();
        }
    }

    public void SetSkillUnlocked(bool unlocked)
    {
        // 必要になったタイミングでも取得を試みる
        FindWeaponInitializer();

        if (weaponInitializer == null)
        {
            // ロック状態への変更なら何もしない
            if (!unlocked) return;

            Debug.LogError(
                "WeaponInitializerが見つかりません！"
                + " 対象オブジェクト：" + gameObject.name
            );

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

            Debug.Log("初期武器の強化をリセットしました。");
        }
    }
}
