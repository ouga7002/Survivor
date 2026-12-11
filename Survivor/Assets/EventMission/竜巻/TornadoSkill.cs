using UnityEngine;

public class TornadoSkill : MonoBehaviour
{
    [Header("スキル基本設定")]
    [SerializeField] private GameObject tornadoPrefab;
    [SerializeField] private float attackInterval = 5.0f;
    [SerializeField] private float baseDamage = 15f;
    [SerializeField] private int spawnCount = 1; // レベルアップで増やす用

    public bool isUnlocked = false;

    private float timer = 0f;
    private PlayerStatus playerStatus;

    private void Start()
    {
        playerStatus = GetComponentInParent<PlayerStatus>();
    }

    private void Update()
    {
        if (!isUnlocked) return;

        timer += Time.deltaTime;
        if (timer >= attackInterval)
        {
            timer = 0f;
            SpawnTornadoes();
        }
    }

    private void SpawnTornadoes()
    {
        if (tornadoPrefab == null) return;

        // PlayerStatusの攻撃力倍率がある場合は掛け合わせる
        float finalDamage = baseDamage;
        // 例: if (playerStatus != null) finalDamage *= playerStatus.attackMultiplier;

        for (int i = 0; i < spawnCount; i++)
        {
            // プレイヤーの少し周囲からランダムに出現させる
            Vector2 offset = Random.insideUnitCircle.normalized * 1.2f;
            Vector3 spawnPos = transform.position + (Vector3)offset;

            GameObject obj = Instantiate(tornadoPrefab, spawnPos, Quaternion.identity);
            if (obj.TryGetComponent<TornadoProjectile>(out var tornado))
            {
                tornado.Initialize(finalDamage);
            }
        }
    }
}