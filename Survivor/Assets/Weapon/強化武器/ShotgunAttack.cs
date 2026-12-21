
using UnityEngine;
using System.Collections;

public class ShotgunAttack : MonoBehaviour
{
    [Header("参照設定")]
    [SerializeField] private Transform aimCursor;
    [SerializeField] private GameObject bulletPrefab;
    [SerializeField] private GameObject shotgunVisualObject;

    [Header("散弾銃のパラメータ")]
    [SerializeField] private float baseWeaponAtk = 15f;
    [SerializeField] private float attackInterval = 2.0f;
    [SerializeField] private float aimDistance = 1.2f;
    [SerializeField] private float showDuration = 0.2f;

    [Header("散弾設定")]
    [SerializeField] private int bulletCount = 3;
    [SerializeField] private int level2BulletCount = 5;
    [SerializeField] private float spreadAngle = 30f;

    [Header("強化レベル")]
    [SerializeField] private bool level2CanPierce = true;

    private int level1BulletCount;
    private bool bulletCountInitialized = false;

    private int upgradeLevel = 1;

    private float attackTimer = 0f;

    private PlayerStatus playerStatus;

    private void Awake()
    {
        InitializeBulletCount();
    }

    private void Start()
    {
        playerStatus = GetComponent<PlayerStatus>();

        if (aimCursor == null)
        {
            GameObject cObj = GameObject.Find("AimCursor");

            if (cObj != null)
                aimCursor = cObj.transform;
        }

        if (shotgunVisualObject != null)
        {
            shotgunVisualObject.SetActive(false);
        }
    }

    // 初期の弾数を保存
    private void InitializeBulletCount()
    {
        if (bulletCountInitialized) return;

        level1BulletCount = bulletCount;
        bulletCountInitialized = true;
    }

    // 強化レベル設定
    public void SetUpgradeLevel(int level)
    {
        InitializeBulletCount();

        upgradeLevel = Mathf.Clamp(level, 1, 2);

        if (upgradeLevel >= 2)
        {
            bulletCount = level2BulletCount;
        }
        else
        {
            bulletCount = level1BulletCount;
        }

        Debug.Log(
            "散弾銃の強化レベル：Lv." + upgradeLevel +
            " / 発射数：" + bulletCount
        );
    }

    private void Update()
    {
        if (aimCursor == null) return;

        attackTimer += Time.deltaTime;

        float currentInterval = attackInterval;

        if (playerStatus != null)
        {
            currentInterval /= Mathf.Max(
                0.01f,
                playerStatus.AttackSpeedMultiplier
            );
        }

        if (attackTimer >= currentInterval)
        {
            attackTimer = 0f;
            StartCoroutine(ShootRoutine());
        }
    }

    private IEnumerator ShootRoutine()
    {
        if (aimCursor == null) yield break;

        Vector3 direction =
            (aimCursor.position - transform.position).normalized;

        float angle =
            Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;

        if (shotgunVisualObject != null)
        {
            shotgunVisualObject.transform.position =
                transform.position + direction * aimDistance;

            shotgunVisualObject.transform.rotation =
                Quaternion.Euler(0f, 0f, angle);

            shotgunVisualObject.SetActive(true);
        }

        yield return new WaitForSeconds(0.05f);

        float totalAtk = baseWeaponAtk;

        if (playerStatus != null)
        {
            totalAtk += playerStatus.CurrentAtk;
        }

        if (bulletPrefab != null)
        {
            for (int i = 0; i < bulletCount; i++)
            {
                float offsetAngle = 0f;

                if (bulletCount > 1)
                {
                    offsetAngle =
                        -spreadAngle / 2f +
                        spreadAngle / (bulletCount - 1) * i;
                }

                float bulletAngle = angle + offsetAngle;

                Vector3 bulletDirection = new Vector3(
                    Mathf.Cos(bulletAngle * Mathf.Deg2Rad),
                    Mathf.Sin(bulletAngle * Mathf.Deg2Rad),
                    0f
                );

                Vector3 spawnPosition;

                if (shotgunVisualObject != null)
                {
                    spawnPosition =
                        shotgunVisualObject.transform.position;
                }
                else
                {
                    spawnPosition =
                        transform.position + direction * aimDistance;
                }

                GameObject bulletObj = Instantiate(
                    bulletPrefab,
                    spawnPosition,
                    Quaternion.Euler(0f, 0f, bulletAngle)
                );

                Bullet bulletScript =
                    bulletObj.GetComponent<Bullet>();

                if (bulletScript != null)
                {
                    bool pierce = upgradeLevel >= 2 && level2CanPierce;

                    bulletScript.Initialize(
                        bulletDirection,
                        totalAtk,
                        pierce
                    );
                }
            }
        }

        yield return new WaitForSeconds(showDuration);

        if (shotgunVisualObject != null)
        {
            shotgunVisualObject.SetActive(false);
        }
    }
}
