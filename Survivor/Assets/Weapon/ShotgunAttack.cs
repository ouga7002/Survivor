
using UnityEngine;
using System.Collections;

public class ShotgunAttack : MonoBehaviour
{
    [Header("参照設定")]
    [SerializeField] private Transform aimCursor;
    [SerializeField] private GameObject bulletPrefab;
    [SerializeField] private GameObject shotgunVisualObject;

    [Header("散弾銃の攻撃パラメータ")]
    [SerializeField] private float baseWeaponAtk = 15f;
    [SerializeField] private float attackInterval = 2f;
    [SerializeField] private float aimDistance = 1.2f;
    [SerializeField] private float showDuration = 0.2f;

    [Header("散弾設定")]
    [SerializeField] private int bulletCount = 3;
    [SerializeField] private float spreadAngle = 30f;

    private float attackTimer;
    private PlayerStatus playerStatus;

    void Start()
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

    void Update()
    {
        if (aimCursor == null) return;

        attackTimer += Time.deltaTime;

        if (attackTimer >= attackInterval)
        {
            attackTimer = 0f;
            StartCoroutine(ShootRoutine());
        }
    }

    IEnumerator ShootRoutine()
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

        if (bulletPrefab != null)
        {
            float totalAtk = baseWeaponAtk;

            if (playerStatus != null)
            {
                totalAtk += playerStatus.CurrentAtk;
            }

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

                Vector3 spawnPosition =
                    shotgunVisualObject != null
                    ? shotgunVisualObject.transform.position
                    : transform.position + direction * aimDistance;

                GameObject bulletObj = Instantiate(
                    bulletPrefab,
                    spawnPosition,
                    Quaternion.Euler(0f, 0f, bulletAngle)
                );

                Bullet bulletScript =
                    bulletObj.GetComponent<Bullet>();

                if (bulletScript != null)
                {
                    bulletScript.Initialize(
                        bulletDirection,
                        totalAtk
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
