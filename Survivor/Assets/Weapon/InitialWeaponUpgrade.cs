
using UnityEngine;

public class InitialWeaponUpgrade : MonoBehaviour, ISkillUnlockable, ILevelableSkill
{
    public string SkillId => "initial_weapon_upgrade";

    [Header("スキルレベル設定")]
    [SerializeField] private int maxLevel = 2;

    private int currentLevel = 0;

    public int CurrentLevel => currentLevel;
    public int MaxLevel => maxLevel;

    private WeaponInitializer weaponInitializer;

    private void Awake()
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

    // スキルの解放・リセット
    public void SetSkillUnlocked(bool unlocked)
    {
        FindWeaponInitializer();

        if (weaponInitializer == null)
        {
            if (!unlocked)
            {
                currentLevel = 0;
                return;
            }

            Debug.LogError(
                "WeaponInitializerが見つかりません！"
                + " 対象オブジェクト：" + gameObject.name
            );

            return;
        }

        if (unlocked)
        {
            // 初回取得はLv.1
            currentLevel = 1;

            weaponInitializer.SetUpgradeLevel(currentLevel);

            Debug.Log("初期武器強化スキルを取得！ Lv.1");
        }
        else
        {
            // スキルリセット
            currentLevel = 0;

            weaponInitializer.ResetUpgrade();

            Debug.Log("初期武器強化スキルをリセットしました。");
        }
    }

    // スキルレベルアップ
    public bool LevelUp()
    {
        if (currentLevel >= maxLevel)
        {
            Debug.Log("初期武器強化スキルは最大レベルです。");
            return false;
        }

        FindWeaponInitializer();

        if (weaponInitializer == null)
        {
            Debug.LogError("WeaponInitializerが見つかりません！");
            return false;
        }

        currentLevel++;

        weaponInitializer.SetUpgradeLevel(currentLevel);

        Debug.Log(
            "初期武器強化スキルがLv."
            + currentLevel + "になりました！"
        );

        return true;
    }
}
