
using UnityEngine;
using System.Collections.Generic;

public class Shuriken : MonoBehaviour, ISkillUnlockable, ILevelableSkill
{
    [Header("参照設定")]
    [Tooltip("手裏剣のPrefab")]
    [SerializeField] private GameObject shurikenPrefab;

    [Header("手裏剣のパラメータ")]
    [Tooltip("手裏剣1個あたりの攻撃力")]
    [SerializeField] private float attackPower = 10f;

    [Tooltip("プレイヤーから手裏剣までの距離")]
    [SerializeField] private float orbitRadius = 1.8f;

    [Tooltip("プレイヤーの周囲を回転する速度")]
    [SerializeField] private float rotationSpeed = 180f;

    [Tooltip("手裏剣自身の回転速度")]
    [SerializeField] private float selfRotationSpeed = 360f;

    [Tooltip("稼働時間")]
    [SerializeField] private float activeDuration = 5f;

    [Tooltip("クールタイム")]
    [SerializeField] private float coolDownDuration = 3f;

    [Header("レベル設定")]
    [Tooltip("スキルの最大レベル")]
    [Min(1)]
    [SerializeField] private int maxLevel = 4;

    [Header("現在の状態")]
    public bool isUnlocked = false;

    // =====================================
    // レベル管理
    // =====================================

    public string SkillId => "shuriken";

    public int CurrentLevel { get; private set; } = 0;

    public int MaxLevel => maxLevel;

    // =====================================
    // 内部変数
    // =====================================

    // 生成した手裏剣を管理
    private readonly List<GameObject> spawnedShurikens =
        new List<GameObject>();

    // 回転角度
    private float currentAngle = 0f;

    // 稼働時間・クールタイム管理
    private float stateTimer = 0f;

    // true = 稼働中 / false = クールタイム中
    private bool isActiveState = true;

    // =====================================
    // スキル解放処理
    // =====================================

    public void SetSkillUnlocked(bool unlocked)
    {
        isUnlocked = unlocked;

        if (unlocked)
        {
            // 初取得ならLv.1
            if (CurrentLevel <= 0)
            {
                CurrentLevel = 1;

                currentAngle = 0f;
                stateTimer = 0f;
                isActiveState = true;

                Debug.Log("手裏剣を取得！ Lv.1");
            }

            UpdateShurikenCount();
        }
        else
        {
            // スキルをロック
            CurrentLevel = 0;

            DestroyAllShurikens();

            currentAngle = 0f;
            stateTimer = 0f;
            isActiveState = true;

            Debug.Log("手裏剣をロックしました");
        }
    }

    // =====================================
    // レベルアップ処理
    // =====================================

    public bool LevelUp()
    {
        if (!isUnlocked)
        {
            Debug.LogWarning(
                "[手裏剣] 未取得のためレベルアップできません"
            );

            return false;
        }

        if (CurrentLevel >= maxLevel)
        {
            Debug.Log(
                "[手裏剣] 最大レベルに到達しています"
            );

            return false;
        }

        int previousLevel = CurrentLevel;

        CurrentLevel++;

        // レベルに応じて手裏剣を追加
        UpdateShurikenCount();

        Debug.Log(
            "[手裏剣] Lv." + previousLevel +
            " → Lv." + CurrentLevel +
            " / 手裏剣数：" + spawnedShurikens.Count
        );

        return true;
    }

    // =====================================
    // 手裏剣の数を更新
    // =====================================

    private void UpdateShurikenCount()
    {
        if (!isUnlocked)
            return;

        if (shurikenPrefab == null)
        {
            Debug.LogError(
                "[手裏剣] Shuriken Prefabが設定されていません"
            );

            return;
        }

        // 現在のレベルと手裏剣の数を一致させる
        while (spawnedShurikens.Count < CurrentLevel)
        {
            CreateShuriken();
        }

        while (spawnedShurikens.Count > CurrentLevel)
        {
            int lastIndex = spawnedShurikens.Count - 1;

            GameObject shuriken = spawnedShurikens[lastIndex];

            if (shuriken != null)
            {
                Destroy(shuriken);
            }

            spawnedShurikens.RemoveAt(lastIndex);
        }

        UpdateShurikenPositions();
    }

    // =====================================
    // 手裏剣を1個生成
    // =====================================

    private void CreateShuriken()
    {
        GameObject shuriken = Instantiate(
            shurikenPrefab,
            transform.position,
            Quaternion.identity,
            transform
        );

        // 当たり判定を取得
        ShurikenHitbox hitbox =
            shuriken.GetComponent<ShurikenHitbox>();

        // なければ追加
        if (hitbox == null)
        {
            hitbox = shuriken.AddComponent<ShurikenHitbox>();
        }

        // 攻撃力を設定
        hitbox.damage = attackPower;

        // 稼働状態に合わせて表示
        shuriken.SetActive(isActiveState);

        spawnedShurikens.Add(shuriken);
    }

    // =====================================
    // すべての手裏剣を削除
    // =====================================

    private void DestroyAllShurikens()
    {
        foreach (GameObject shuriken in spawnedShurikens)
        {
            if (shuriken != null)
            {
                Destroy(shuriken);
            }
        }

        spawnedShurikens.Clear();
    }

    // =====================================
    // 更新処理
    // =====================================

    private void Update()
    {
        if (!isUnlocked)
            return;

        // 稼働時間・クールタイムを管理
        stateTimer += Time.deltaTime;

        if (isActiveState)
        {
            // 稼働時間終了
            if (stateTimer >= activeDuration)
            {
                isActiveState = false;
                stateTimer = 0f;

                SetAllShurikensActive(false);

                Debug.Log("[手裏剣] クールタイム開始");
            }
        }
        else
        {
            // クールタイム終了
            if (stateTimer >= coolDownDuration)
            {
                isActiveState = true;
                stateTimer = 0f;

                SetAllShurikensActive(true);

                Debug.Log("[手裏剣] 再稼働");
            }

            return;
        }

        // 回転角度を更新
        currentAngle += rotationSpeed * Time.deltaTime;

        if (currentAngle >= 360f)
        {
            currentAngle %= 360f;
        }

        // 手裏剣の位置を更新
        UpdateShurikenPositions();

        // 手裏剣自身を回転
        RotateShurikens();
    }

    // =====================================
    // 手裏剣の配置
    // =====================================

    private void UpdateShurikenPositions()
    {
        int count = spawnedShurikens.Count;

        if (count == 0)
            return;

        for (int i = 0; i < count; i++)
        {
            GameObject shuriken = spawnedShurikens[i];

            if (shuriken == null)
                continue;

            // 手裏剣同士を等間隔に配置
            float angleOffset = 360f / count * i;

            float angle = currentAngle + angleOffset;

            float radian = angle * Mathf.Deg2Rad;

            float x = Mathf.Cos(radian) * orbitRadius;
            float y = Mathf.Sin(radian) * orbitRadius;

            shuriken.transform.localPosition =
                new Vector3(x, y, 0f);
        }
    }

    // =====================================
    // 手裏剣自身の回転
    // =====================================

    private void RotateShurikens()
    {
        foreach (GameObject shuriken in spawnedShurikens)
        {
            if (shuriken == null || !shuriken.activeSelf)
                continue;

            shuriken.transform.Rotate(
                0f,
                0f,
                selfRotationSpeed * Time.deltaTime
            );
        }
    }

    // =====================================
    // 全手裏剣の表示切り替え
    // =====================================

    private void SetAllShurikensActive(bool active)
    {
        foreach (GameObject shuriken in spawnedShurikens)
        {
            if (shuriken != null)
            {
                shuriken.SetActive(active);
            }
        }
    }

    // =====================================
    // 現在の手裏剣数取得
    // =====================================

    public int GetShurikenCount()
    {
        return spawnedShurikens.Count;
    }
}

// =====================================
// 手裏剣の当たり判定
// =====================================

public class ShurikenHitbox : MonoBehaviour
{
    public float damage = 10f;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        // 敵の本体または親オブジェクトからEnemyHealthを取得
        EnemyHealth enemyHealth =
            collision.GetComponentInParent<EnemyHealth>();

        if (enemyHealth != null)
        {
            enemyHealth.TakeDamage(damage);
        }
    }
}
