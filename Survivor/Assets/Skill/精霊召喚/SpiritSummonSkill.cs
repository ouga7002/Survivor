using UnityEngine;

public class SpiritSummonSkill : MonoBehaviour, ISkillUnlockable
{
    [Header("精霊設定")]
    [SerializeField] private GameObject spiritPrefab;

    [Header("召喚位置")]
    [SerializeField] private Vector2 spawnOffset = new Vector2(0f, -0.5f);

    private bool hasSummoned = false;

    public string SkillId => "spirit";

    public void SetSkillUnlocked(bool unlocked)
    {
        if (!unlocked || hasSummoned) return;

        GameObject playerObject = GameObject.FindGameObjectWithTag("Player");

        if (playerObject == null)
        {
            Debug.LogError("Playerが見つかりません。");
            return;
        }

        if (spiritPrefab == null)
        {
            Debug.LogError("Spirit Prefabが設定されていません。");
            return;
        }

        Instantiate(
            spiritPrefab,
            (Vector2)playerObject.transform.position + spawnOffset,
            Quaternion.identity
        );

        hasSummoned = true;
    }
}
