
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

    private bool isUpgraded = false;

    void Awake()
    {
        knifeAttack = GetComponent<KnifeAttack>();
        gunAttack = GetComponent<GunAttack>();
        katanaAttack = GetComponent<KatanaAttack>();
        shotgunAttack = GetComponent<ShotgunAttack>();
    }

    void Start()
    {
        ApplyWeapon();
    }

    public void ApplyWeapon()
    {
        bool useGun = WeaponSelectManager.SelectedWeapon == "Gun";

        if (isUpgraded)
        {
            SetWeapon(
                !useGun,
                !useGun,
                useGun,
                useGun
            );
        }
        else
        {
            SetWeapon(
                !useGun,
                useGun,
                false,
                false
            );
        }
    }

    public void ApplyUpgrade()
    {
        isUpgraded = true;
        ApplyWeapon();
    }

    public void ResetUpgrade()
    {
        isUpgraded = false;
        ApplyWeapon();
    }

    private void SetWeapon(
        bool knife,
        bool gun,
        bool katana,
        bool shotgun)
    {
        if (knifeObject != null)
            knifeObject.SetActive(knife);

        if (gunObject != null)
            gunObject.SetActive(gun);

        if (katanaObject != null)
            katanaObject.SetActive(katana);

        if (shotgunObject != null)
            shotgunObject.SetActive(shotgun);

        if (knifeAttack != null)
            knifeAttack.enabled = knife;

        if (gunAttack != null)
            gunAttack.enabled = gun;

        if (katanaAttack != null)
            katanaAttack.enabled = katana;

        if (shotgunAttack != null)
            shotgunAttack.enabled = shotgun;
    }
}
