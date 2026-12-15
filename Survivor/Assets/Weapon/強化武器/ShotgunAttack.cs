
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
    [SerializeField] private float spreadAngle = 30f;

    private float attackTimer = 0f;
    private PlayerStatus playerStatus;

    void Start()
    {
        playerStatus = GetComponent<PlayerStatus>();

        // AimCursorを取得
        if (aimCursor == null)
        {
            GameObject cObj = GameObject.Find("AimCursor");

            if (cObj != null)
            {
                aimCursor = cObj.transform;
            }
        }

        // 最初はショットガンを非表示
        if (shotgunVisualObject != null)
        {
            shotgunVisualObject.SetActive(false);
        }
    }

    void Update()
    {
        if (aimCursor == null) return;

        attackTimer += Time.deltaTime;

        float currentInterval = attackInterval;

        if (playerStatus != null)
        {
            currentInterval /= Mathf.Max(0.01f, playerStatus.AttackSpeedMultiplier);
        }

        if (attackTimer >= currentInterval)
        {
            attackTimer = 0f;
            StartCoroutine(ShootRoutine());
        }
    }

    IEnumerator ShootRoutine()
    {
        if (aimCursor == null) yield break;

        // カーソル方向を取得
        Vector3 direction =
            (aimCursor.position - transform.position).normalized;

        // カーソル方向の角度を計算
        float angle =
            Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;

        // ショットガンを表示して向きを合わせる
        if (shotgunVisualObject != null)
        {
            shotgunVisualObject.transform.position =
                transform.position + direction * aimDistance;

            shotgunVisualObject.transform.rotation =
                Quaternion.Euler(0f, 0f, angle);

            shotgunVisualObject.SetActive(true);
        }

        // 銃を表示してから少し待つ（通常銃と同じ）
        yield return new WaitForSeconds(0.05f);

        // プレイヤーの攻撃力を加算
        float totalAtk = baseWeaponAtk;

        if (playerStatus != null)
        {
            totalAtk += playerStatus.CurrentAtk;
        }

        // 3発同時発射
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
                    bulletScript.Initialize(
                        bulletDirection,
                        totalAtk
                    );
                }
            }
        }

        // 銃の表示時間（通常銃と同じ）
        yield return new WaitForSeconds(showDuration);

        if (shotgunVisualObject != null)
        {
            shotgunVisualObject.SetActive(false);
        }
    }
}
