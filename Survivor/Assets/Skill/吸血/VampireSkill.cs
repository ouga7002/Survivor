
using UnityEngine;

public class VampireSkill : MonoBehaviour, ISkillUnlockable, ILevelableSkill
{
    [Header("参照設定")]
    [SerializeField] private GameObject healEffectPrefab;

    [Header("吸血パラメータ")]
    [SerializeField] private float healAmount = 1f;
    [SerializeField] private Vector3 effectScale = new Vector3(1f, 1f, 1f);
    [SerializeField] private int sortingOrderOffset = 10;

    [Header("レベル別回復量")]
    [SerializeField] private float level1HealAmount = 1f;
    [SerializeField] private float level2HealAmount = 3f;
    [SerializeField] private float level3HealAmount = 5f;

    [Header("レベル設定")]
    [SerializeField] private int maxLevel = 3;

    [Header("スキル状態")]
    public bool isUnlocked = false;

    private PlayerStatus playerStatus;
    private float effectCooldownTimer = 0f;

    // =====================================
    // 共通スキル管理
    // =====================================

    public string SkillId => "vampire";

    public int CurrentLevel { get; private set; } = 0;

    public int MaxLevel => maxLevel;

    // =====================================
    // スキル解放・ロック
    // =====================================

    public void SetSkillUnlocked(bool unlocked)
    {
        isUnlocked = unlocked;

        if (isUnlocked)
        {
            // 初回解放時はLv.1
            if (CurrentLevel <= 0)
            {
                CurrentLevel = 1;
            }

            UpdateHealAmount();
        }
        else
        {
            CurrentLevel = 0;
            healAmount = level1HealAmount;
        }
    }

    // =====================================
    // レベルアップ
    // =====================================

    public bool LevelUp()
    {
        if (!isUnlocked)
        {
            return false;
        }

        if (CurrentLevel >= MaxLevel)
        {
            Debug.Log("吸血スキルは最大レベルです！");
            return false;
        }

        CurrentLevel++;

        UpdateHealAmount();

        Debug.Log(
            "吸血スキル Lv." + CurrentLevel +
            " 回復量：" + healAmount
        );

        return true;
    }

    // =====================================
    // レベルに応じた回復量設定
    // =====================================

    private void UpdateHealAmount()
    {
        switch (CurrentLevel)
        {
            case 1:
                healAmount = level1HealAmount;
                break;

            case 2:
                healAmount = level2HealAmount;
                break;

            case 3:
                healAmount = level3HealAmount;
                break;

            default:
                healAmount = level1HealAmount;
                break;
        }
    }

    // =====================================
    // 初期設定
    // =====================================

    void Start()
    {
        playerStatus = GetComponent<PlayerStatus>();

        if (isUnlocked && CurrentLevel <= 0)
        {
            CurrentLevel = 1;
            UpdateHealAmount();
        }
    }

    // =====================================
    // 更新処理
    // =====================================

    void Update()
    {
        if (!isUnlocked) return;

        if (effectCooldownTimer > 0f)
        {
            effectCooldownTimer -= Time.deltaTime;
        }
    }

    // =====================================
    // 吸血処理
    // 各武器のヒット時に呼び出す
    // =====================================

    public void OnWeaponHit(float dealtDamage)
    {
        if (!isUnlocked) return;

        if (playerStatus == null)
        {
            playerStatus = GetComponent<PlayerStatus>();

            if (playerStatus == null) return;
        }

        // HP回復
        playerStatus.Heal(healAmount);

        // 回復エフェクト
        if (effectCooldownTimer <= 0f && healEffectPrefab != null)
        {
            effectCooldownTimer = 0.1f;

            GameObject effect = Instantiate(
                healEffectPrefab,
                transform.position,
                Quaternion.identity
            );

            effect.transform.SetParent(transform);
            effect.transform.localScale = effectScale;

            SpriteRenderer[] srs =
                effect.GetComponentsInChildren<SpriteRenderer>(true);

            foreach (var sr in srs)
            {
                sr.sortingOrder += sortingOrderOffset;
            }

            SpriteRenderer mainSr =
                effect.GetComponent<SpriteRenderer>();

            if (mainSr != null)
            {
                mainSr.sortingOrder += sortingOrderOffset;
            }

            Destroy(effect, 0.5f);
        }
    }
}
