
using UnityEngine;

public class TornadoSkill : MonoBehaviour, ISkillUnlockable
{
    [Header("ガチャ設定")]
    [SerializeField] private string skillId = "tornado";
    [SerializeField] private bool isUnlocked = false;

    [Header("スキル基本設定")]
    [SerializeField] private GameObject tornadoPrefab;
    [SerializeField] private float attackInterval = 5.0f;
    [SerializeField] private float baseDamage = 15f;
    [SerializeField] private int spawnCount = 1;

    private float timer = 0f;
    private PlayerStatus playerStatus;

    public string SkillId => skillId;

    private void Start()
    {
        playerStatus = GetComponentInParent<PlayerStatus>();
    }

    private void Update()
    {
        if (!isUnlocked)
            return;

        timer += Time.deltaTime;

        if (timer >= attackInterval)
        {
            timer = 0f;
            SpawnTornadoes();
        }
    }

    // ガチャから呼び出される
    public void SetSkillUnlocked(bool unlocked)
    {
        isUnlocked = unlocked;

        if (!unlocked)
        {
            timer = 0f;
        }
    }

    private void SpawnTornadoes()
    {
        if (tornadoPrefab == null)
        {
            Debug.LogWarning("TornadoSkill：TornadoPrefabが設定されていません。");
            return;
        }

        float finalDamage = baseDamage;

        // プレイヤーの攻撃力を反映したい場合はここで倍率を掛ける
        // PlayerStatus側に対応する倍率がある場合に設定してください。

        for (int i = 0; i < spawnCount; i++)
        {
            // プレイヤーの周囲からランダムに出現
            Vector2 offset = Random.insideUnitCircle.normalized * 1.2f;
            Vector3 spawnPos = transform.position + (Vector3)offset;

            GameObject obj = Instantiate(
                tornadoPrefab,
                spawnPos,
                Quaternion.identity
            );

            if (obj.TryGetComponent<TornadoProjectile>(out var tornado))
            {
                tornado.Initialize(finalDamage);
            }
        }
    }
}
