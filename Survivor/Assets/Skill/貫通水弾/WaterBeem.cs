using UnityEngine;

public class WaterBeemSkill : MonoBehaviour, ISkillUnlockable
{
    [Header("水弾の設定")]
    [SerializeField] private GameObject waterbeemPrefab;
    [SerializeField] private float damage = 10f;
    [SerializeField] private float attackInterval = 2f;
    [SerializeField] private float projectileSpeed = 12f;
    [SerializeField] private float projectileLifetime = 5f;
    [SerializeField] private float rotationOffset = 0f;

    [Header("エイムカーソル")]
    [SerializeField] private AimCursor aimCursor;

    private bool isUnlocked = false;
    private float attackTimer = 0f;

    public string SkillId => "waterbeem";

    private void Update()
    {
        if (!isUnlocked || waterbeemPrefab == null || aimCursor == null)
        {
            return;
        }

        attackTimer += Time.deltaTime;

        if (attackTimer >= attackInterval)
        {
            attackTimer = 0f;
            Shootwaterbeem();
        }
    }

    private void Shootwaterbeem()
    {
        // エイムカーソルの位置から発射
        Vector3 spawnPosition = aimCursor.transform.position;

        // エイムカーソルの方向を取得
        Vector2 direction = aimCursor.AimDirection;

        if (direction.sqrMagnitude <= 0f)
        {
            return;
        }

        // 弾の向きを発射方向に合わせる
        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
        Quaternion rotation = Quaternion.Euler(0f, 0f, angle + rotationOffset);

        GameObject waterbeem = Instantiate(
            waterbeemPrefab,
            spawnPosition,
            rotation
        );

        WaterProjectile projectile = waterbeem.GetComponent<WaterProjectile>();

        if (projectile != null)
        {
            projectile.Initialize(
                direction,
                damage,
                projectileSpeed,
                projectileLifetime
            );
        }
    }

    public void SetSkillUnlocked(bool unlocked)
    {
        isUnlocked = unlocked;
    }
}
