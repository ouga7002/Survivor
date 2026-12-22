using UnityEngine;

public class CrabSummonSkill : MonoBehaviour, ISkillUnlockable
{
    [Header("蟹の召喚設定")]
    [SerializeField] private GameObject crabPrefab;
    [SerializeField] private Vector2 spawnOffset = new Vector2(0f, -0.5f);

    private bool isUnlocked = false;
    private bool hasSummoned = false;

    public string SkillId => "crab";

    public void SetSkillUnlocked(bool unlocked)
    {
        isUnlocked = unlocked;

        if (!isUnlocked || hasSummoned)
        {
            return;
        }

        SummonCrab();
    }

    private void SummonCrab()
    {
        if (crabPrefab == null)
        {
            Debug.LogError("蟹のPrefabが設定されていません", gameObject);
            return;
        }

        GameObject playerObject =
            GameObject.FindGameObjectWithTag("Player");

        if (playerObject == null)
        {
            Debug.LogError("Playerが見つかりません", gameObject);
            return;
        }

        Vector3 spawnPosition =
            playerObject.transform.position +
            new Vector3(spawnOffset.x, spawnOffset.y, 0f);

        Instantiate(crabPrefab, spawnPosition, Quaternion.identity);

        hasSummoned = true;

        Debug.Log("蟹を召喚しました！");
    }
}
