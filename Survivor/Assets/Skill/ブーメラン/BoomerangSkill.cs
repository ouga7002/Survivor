using UnityEngine;

public class BoomerangSkill : MonoBehaviour, ISkillUnlockable
{
    [Header("ブーメラン設定")]
    [SerializeField] private GameObject boomerangPrefab;
    [SerializeField] private float damage = 10f;
    [SerializeField] private float attackInterval = 2f;

    [Header("移動設定")]
    [SerializeField] private float outboundDuration = 0.5f;
    [SerializeField] private float returnDuration = 0.5f;
    [SerializeField] private float arcHeight = 1.5f;

    private bool isUnlocked = false;
    private float attackTimer = 0f;

    public string SkillId => "boomerang";

    void Update()
    {
        if (!isUnlocked || boomerangPrefab == null)
            return;

        attackTimer += Time.deltaTime;

        if (attackTimer < attackInterval)
            return;

        Transform target = FindClosestEnemy();

        if (target == null)
            return;

        attackTimer = 0f;

        ThrowBoomerang(target);
    }

    // =====================================
    // 最も近い敵を検索
    // =====================================

    Transform FindClosestEnemy()
    {
        GameObject[] enemies = GameObject.FindGameObjectsWithTag("Enemy");
        GameObject[] bosses = GameObject.FindGameObjectsWithTag("Boss");

        Transform closestTarget = null;
        float closestDistance = Mathf.Infinity;

        CheckTargets(enemies, ref closestTarget, ref closestDistance);
        CheckTargets(bosses, ref closestTarget, ref closestDistance);

        return closestTarget;
    }

    void CheckTargets(
        GameObject[] targets,
        ref Transform closestTarget,
        ref float closestDistance)
    {
        foreach (GameObject target in targets)
        {
            if (target == null) continue;

            float distance = Vector2.Distance(
                transform.position,
                target.transform.position
            );

            if (distance < closestDistance)
            {
                closestDistance = distance;
                closestTarget = target.transform;
            }
        }
    }

    // =====================================
    // ブーメランを投げる
    // =====================================

    void ThrowBoomerang(Transform target)
    {
        GameObject boomerang = Instantiate(
            boomerangPrefab,
            transform.position,
            Quaternion.identity
        );

        BoomerangProjectile projectile =
            boomerang.GetComponent<BoomerangProjectile>();

        if (projectile != null)
        {
            projectile.Initialize(
                transform,
                target.position,
                damage,
                outboundDuration,
                returnDuration,
                arcHeight
            );
        }
    }

    // =====================================
    // スキル解放
    // =====================================

    public void SetSkillUnlocked(bool unlocked)
    {
        isUnlocked = unlocked;
    }
}

