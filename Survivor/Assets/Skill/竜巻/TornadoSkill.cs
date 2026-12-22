using UnityEngine;

public class TornadoSkill : MonoBehaviour, ISkillUnlockable
{
    [Header("ガチャ設定")]
    [SerializeField] private string skillId = "tornado";
    [SerializeField] private bool isUnlocked = false;

    [Header("スキル基本設定")]
    [SerializeField] private GameObject tornadoPrefab;
    [SerializeField] private float attackInterval = 5.0f;
    [SerializeField] private float baseDamage = 5f;
    [SerializeField] private int spawnCount = 1;

    private float timer = 0f;
    private int activeTornadoCount = 0;

    public string SkillId => skillId;

    private void Update()
    {
        if (!isUnlocked)
            return;

        // 竜巻が残っている間はクールダウンを進めない
        if (activeTornadoCount > 0)
            return;

        timer += Time.deltaTime;

        if (timer >= attackInterval)
        {
            SpawnTornadoes();
        }
    }

    // ガチャから呼び出される
    public void SetSkillUnlocked(bool unlocked)
    {
        isUnlocked = unlocked;

        if (unlocked)
        {
            // 解放直後に一度目の竜巻を召喚できるようにする
            if (activeTornadoCount == 0)
                timer = attackInterval;
        }
        else
        {
            timer = 0f;
        }
    }

    private void SpawnTornadoes()
    {
        if (tornadoPrefab == null)
        {
            Debug.LogWarning("TornadoSkill：TornadoPrefabが設定されていません。");
            timer = 0f;
            return;
        }

        timer = 0f;

        for (int i = 0; i < spawnCount; i++)
        {
            Vector2 offset = Random.insideUnitCircle.normalized * 1.2f;
            Vector3 spawnPos = transform.position + (Vector3)offset;

            GameObject obj = Instantiate(
                tornadoPrefab,
                spawnPos,
                Quaternion.identity
            );

            if (obj.TryGetComponent<TornadoProjectile>(out var tornado))
            {
                activeTornadoCount++;
                tornado.Initialize(baseDamage, this);
            }
            else
            {
                Debug.LogWarning(
                    "TornadoSkill：生成したPrefabにTornadoProjectileがありません。"
                );
                Destroy(obj);
            }
        }
    }

    // TornadoProjectileが消滅したときに呼び出される
    public void OnTornadoDestroyed()
    {
        activeTornadoCount--;

        if (activeTornadoCount < 0)
            activeTornadoCount = 0;

        // すべての竜巻が消えた時点からクールダウン開始
        if (activeTornadoCount == 0)
        {
            timer = 0f;
        }
    }
}