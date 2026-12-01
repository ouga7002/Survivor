
using UnityEngine;

public class KatanaHitbox : MonoBehaviour
{
    [Header("刀の基本攻撃力")]
    [SerializeField] private float baseWeaponAtk = 3f;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        string objName = collision.name.ToLower();

        if (collision.CompareTag("Enemy") ||
            collision.CompareTag("Boss") ||
            objName.Contains("enemy") ||
            objName.Contains("boss") ||
            objName.Contains("中ボス"))
        {
            EnemyHealth enemyHealth =
                collision.GetComponent<EnemyHealth>();

            if (enemyHealth != null)
            {
                PlayerStatus playerStatus =
                    FindFirstObjectByType<PlayerStatus>();

                float totalAtk = baseWeaponAtk;

                if (playerStatus != null)
                {
                    totalAtk += playerStatus.CurrentAtk;
                }

                enemyHealth.TakeDamage(totalAtk);

                VampireSkill vampire =
                    FindFirstObjectByType<VampireSkill>();

                if (vampire != null)
                {
                    vampire.OnWeaponHit(totalAtk);
                }

                Debug.Log(
                    $"[攻撃成功] 刀が {collision.name} にヒット！ 総ダメージ: {totalAtk}"
                );
            }
        }
    }
}
