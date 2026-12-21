
using UnityEngine;

public class WeaponInitializer : MonoBehaviour
{
    [Header("武器オブジェクト")]
    [SerializeField] private GameObject knifeObject;
    [SerializeField] private GameObject gunObject;
    [SerializeField] private GameObject katanaObject;
    [SerializeField] private GameObject shotgunObject;

    private KnifeAttack knifeAttack;
    private GunAttack gunAttack;
    private KatanaAttack katanaAttack;
    private ShotgunAttack shotgunAttack;

    private int upgradeLevel = 0;

    public int UpgradeLevel => upgradeLevel;

    private void Awake()
    {
        knifeAttack = GetComponent<KnifeAttack>();
        gunAttack = GetComponent<GunAttack>();
        katanaAttack = GetComponent<KatanaAttack>();
        shotgunAttack = GetComponent<ShotgunAttack>();
    }

    private void Start()
    {
        ApplyWeapon();
    }

    // 武器の状態を適用
    public void ApplyWeapon()
    {
        bool useGun = WeaponSelectManager.SelectedWeapon == "Gun";

        if (upgradeLevel >= 1)
        {
            if (useGun)
            {
                SetWeapon(false, false, false, true);
            }
            else
            {
                SetWeapon(false, false, true, false);
            }
        }
        else
        {
            if (useGun)
            {
                SetWeapon(false, true, false, false);
            }
            else
            {
                SetWeapon(true, false, false, false);
            }
        }
    }

    // 初回強化
    public void ApplyUpgrade()
    {
        SetUpgradeLevel(1);
    }

    // 強化レベル設定
    public void SetUpgradeLevel(int level)
    {
        upgradeLevel = Mathf.Clamp(level, 0, 2);

        ApplyWeapon();

        Debug.Log(
            "武器強化レベルをLv."
            + upgradeLevel + "に設定しました。"
        );
    }

    // 強化リセット
    public void ResetUpgrade()
    {
        upgradeLevel = 0;

        ApplyWeapon();

        Debug.Log("武器強化をリセットしました。");
    }

    // 武器切り替え
    private void SetWeapon(
        bool knife,
        bool gun,
        bool katana,
        bool shotgun)
    {
        // ここが今回の重要な修正箇所
        // 武器を有効にする前に強化レベルを渡す

        if (katanaAttack != null)
        {
            katanaAttack.SetUpgradeLevel(
                Mathf.Max(1, upgradeLevel)
            );
        }

        if (shotgunAttack != null)
        {
            shotgunAttack.SetUpgradeLevel(
                Mathf.Max(1, upgradeLevel)
            );
        }

        // オブジェクト切り替え
        if (knifeObject != null)
            knifeObject.SetActive(knife);

        if (gunObject != null)
            gunObject.SetActive(gun);

        if (katanaObject != null)
            katanaObject.SetActive(katana);

        if (shotgunObject != null)
            shotgunObject.SetActive(shotgun);

        // スクリプト切り替え
        if (knifeAttack != null)
            knifeAttack.enabled = knife;

        if (gunAttack != null)
            gunAttack.enabled = gun;

        if (katanaAttack != null)
            katanaAttack.enabled = katana;

        if (shotgunAttack != null)
            shotgunAttack.enabled = shotgun;

        Debug.Log(
            $"武器切り替え：Knife={knife}, Gun={gun}, " +
            $"Katana={katana}, Shotgun={shotgun}, " +
            $"Level={upgradeLevel}"
        );
    }
}
