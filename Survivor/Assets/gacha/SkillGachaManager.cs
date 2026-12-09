
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class SkillGachaManager : MonoBehaviour
{
    public enum GachaState
    {
        None,
        Drawing,
        Selecting
    }

    // =====================================
    // スキルカード設定
    // =====================================

    [System.Serializable]
    public class SkillCardUI
    {
        [Header("カード全体")]
        public GameObject cardObject;

        [Header("スキル画像")]
        public Image skillImage;

        [Header("スキル名")]
        public TextMeshProUGUI skillNameText;

        [Header("レアリティ表示")]
        public TextMeshProUGUI rarityText;

        [HideInInspector]
        public Vector3 originalScale;
    }

    [Header("UIパネル設定")]
    [SerializeField] private GameObject hudPromptUI;

    [Header("3択スキルUI")]
    [SerializeField] private SkillCardUI skill1UI;
    [SerializeField] private SkillCardUI skill2UI;
    [SerializeField] private SkillCardUI skill3UI;

    [Header("GP表示")]
    [SerializeField] private TextMeshProUGUI gpText;

    [Header("ガチャ設定")]
    [SerializeField] private int gachaCost = 100;

    [Header("レアリティ排出率")]
    [Range(0f, 100f)]
    [SerializeField] private float normalRate = 60f;

    [Range(0f, 100f)]
    [SerializeField] private float rareRate = 30f;

    [Range(0f, 100f)]
    [SerializeField] private float superRareRate = 9f;

    [Range(0f, 100f)]
    [SerializeField] private float ultraRareRate = 1f;

    [Header("ガチャ演出設定")]
    [SerializeField] private GameObject magicCircleObject;
    [SerializeField] private Animator magicCircleAnimator;

    [SerializeField] private float gachaEffectDuration = 1.5f;

    [Header("ガチャ誘導UI設定")]
    [SerializeField] private Image hudPromptImage;
    [SerializeField] private float pulseSpeed = 2f;
    [SerializeField] private float pulseScale = 1.05f;

    [Range(0f, 1f)]
    [SerializeField] private float grayBrightness = 0.35f;

    [Header("プレイヤー設定")]
    [SerializeField] private GameObject playerObject;

    [Header("スキルデータ設定")]
    [SerializeField]
    private List<SkillData> skillDatabase = new List<SkillData>();

    // =====================================
    // 内部データ
    // =====================================

    private GachaState currentState = GachaState.None;

    private PlayerStatus playerStatus;

    private Vector3 hudPromptBaseScale;
    private Transform hudPromptTransform;

    private Dictionary<string, ISkillUnlockable> skillLookup =
        new Dictionary<string, ISkillUnlockable>();

    private HashSet<string> ownedSkillIds =
        new HashSet<string>();

    private List<SkillData> currentCandidates =
        new List<SkillData>();

    private int selectedIndex = 0;

    private bool isDrawing = false;

    private int lastHorizontalDirection = 0;

    // =====================================
    // 初期設定
    // =====================================

    void Awake()
    {
        FindPlayer();

        BuildSkillLookup();

        ResetAllSkills();

        SetupGachaPromptUI();

        SetupSkillCards();

        if (magicCircleObject != null)
        {
            magicCircleObject.SetActive(false);
        }

        UpdateUIState(GachaState.None);

        UpdateGPText();

        UpdateGachaPromptUI();
    }

    // =====================================
    // プレイヤー取得
    // =====================================

    void FindPlayer()
    {
        if (playerObject == null)
        {
            playerObject = GameObject.Find("player2_0");
        }

        if (playerObject == null)
        {
            playerObject = GameObject.FindWithTag("Player");
        }

        if (playerObject == null)
        {
            Debug.LogError("[Gacha] Playerが見つかりません。");
            return;
        }

        playerStatus = playerObject.GetComponent<PlayerStatus>();

        if (playerStatus == null)
        {
            Debug.LogError("[Gacha] PlayerStatusが見つかりません。");
        }
    }

    // =====================================
    // HUD初期設定
    // =====================================

    void SetupGachaPromptUI()
    {
        if (hudPromptImage == null && hudPromptUI != null)
        {
            hudPromptImage = hudPromptUI.GetComponent<Image>();
        }

        if (hudPromptImage != null)
        {
            hudPromptTransform = hudPromptImage.transform;
            hudPromptBaseScale = hudPromptTransform.localScale;
        }
        else
        {
            Debug.LogWarning("[Gacha] HUDのImageが設定されていません。");
        }
    }

    // =====================================
    // スキルカード初期設定
    // =====================================

    void SetupSkillCards()
    {
        SetupOneCard(skill1UI);
        SetupOneCard(skill2UI);
        SetupOneCard(skill3UI);

        HideAllSkillCards();
    }

    void SetupOneCard(SkillCardUI card)
    {
        if (card == null) return;

        if (card.cardObject != null)
        {
            card.originalScale = card.cardObject.transform.localScale;
        }

        if (card.skillImage == null)
        {
            Debug.LogWarning("[Gacha] SkillImageが未設定です。");
        }

        if (card.skillNameText == null)
        {
            Debug.LogWarning("[Gacha] SkillNameTextが未設定です。");
        }
    }

    // =====================================
    // スキル自動登録
    // =====================================

    void BuildSkillLookup()
    {
        skillLookup.Clear();

        if (playerObject == null) return;

        MonoBehaviour[] components =
            playerObject.GetComponents<MonoBehaviour>();

        foreach (MonoBehaviour component in components)
        {
            ISkillUnlockable skill =
                component as ISkillUnlockable;

            if (skill == null) continue;

            if (string.IsNullOrEmpty(skill.SkillId))
            {
                Debug.LogWarning("[Gacha] SkillIdが空です。");
                continue;
            }

            if (skillLookup.ContainsKey(skill.SkillId))
            {
                Debug.LogWarning(
                    "[Gacha] スキルIDが重複しています: " + skill.SkillId
                );

                continue;
            }

            skillLookup.Add(skill.SkillId, skill);

            Debug.Log("[Gacha] スキル登録: " + skill.SkillId);
        }
    }

    // =====================================
    // スキル初期化
    // =====================================

    void ResetAllSkills()
    {
        ownedSkillIds.Clear();

        foreach (var skill in skillLookup.Values)
        {
            skill.SetSkillUnlocked(false);
        }
    }

    // =====================================
    // 更新処理
    // =====================================

    void Update()
    {
        UpdateGPText();
        UpdateGachaPromptUI();

        if (currentState == GachaState.Drawing)
        {
            return;
        }

        if (currentState == GachaState.Selecting)
        {
            UpdateSkillSelectionInput();
            return;
        }

        if (currentState == GachaState.None)
        {
            if (Input.GetKeyDown(KeyCode.Y) ||
                Input.GetButtonDown("Fire3"))
            {
                if (CanOpenGacha())
                {
                    DrawGacha();
                }
                else
                {
                    Debug.Log("[Gacha] GPが足りません。");
                }
            }
        }
    }

    // =====================================
    // スキル選択入力
    // =====================================

    void UpdateSkillSelectionInput()
    {
        bool keyboardMoved = false;

        if (Input.GetKeyDown(KeyCode.LeftArrow))
        {
            MoveSelection(-1);
            keyboardMoved = true;
        }
        else if (Input.GetKeyDown(KeyCode.RightArrow))
        {
            MoveSelection(1);
            keyboardMoved = true;
        }

        // ゲームパッド十字キー
        float horizontal = Input.GetAxisRaw("Horizontal");

        int currentDirection = 0;

        if (horizontal > 0.5f)
        {
            currentDirection = 1;
        }
        else if (horizontal < -0.5f)
        {
            currentDirection = -1;
        }

        if (!keyboardMoved &&
            currentDirection != 0 &&
            lastHorizontalDirection == 0)
        {
            MoveSelection(currentDirection);
        }

        lastHorizontalDirection = currentDirection;

        // 決定：Enter / Aボタン
        if (Input.GetKeyDown(KeyCode.Return) ||
            Input.GetKeyDown(KeyCode.KeypadEnter) ||
            Input.GetButtonDown("Fire1"))
        {
            ConfirmSelection();
        }
    }

    // =====================================
    // 選択カード変更
    // =====================================

    void MoveSelection(int direction)
    {
        if (currentCandidates.Count <= 1) return;

        selectedIndex += direction;

        if (selectedIndex < 0)
        {
            selectedIndex = currentCandidates.Count - 1;
        }
        else if (selectedIndex >= currentCandidates.Count)
        {
            selectedIndex = 0;
        }

        UpdateCardSelectionVisual();

        Debug.Log(
            "[Gacha] 選択中：" +
            currentCandidates[selectedIndex].skillName
        );
    }

    // =====================================
    // 選択カードの見た目
    // =====================================

    void UpdateCardSelectionVisual()
    {
        UpdateOneCardSelection(skill1UI, 0);
        UpdateOneCardSelection(skill2UI, 1);
        UpdateOneCardSelection(skill3UI, 2);
    }

    void UpdateOneCardSelection(SkillCardUI card, int index)
    {
        if (card == null || card.cardObject == null) return;

        if (index >= currentCandidates.Count)
        {
            card.cardObject.transform.localScale = card.originalScale;
            return;
        }

        float scale = index == selectedIndex ? 1.12f : 1f;

        card.cardObject.transform.localScale =
            card.originalScale * scale;
    }

    // =====================================
    // 選択確定
    // =====================================

    void ConfirmSelection()
    {
        if (currentCandidates.Count == 0) return;

        if (selectedIndex < 0 ||
            selectedIndex >= currentCandidates.Count)
        {
            return;
        }

        SkillData selectedSkill =
            currentCandidates[selectedIndex];

        AcquireSkill(selectedSkill);

        currentCandidates.Clear();

        HideAllSkillCards();

        UpdateUIState(GachaState.None);

        UpdateGPText();
        UpdateGachaPromptUI();
    }

    // =====================================
    // ガチャ可能か確認
    // =====================================

    bool CanOpenGacha()
    {
        if (playerStatus == null) return false;

        return playerStatus.CurrentGP >= gachaCost;
    }

    // =====================================
    // GP表示
    // =====================================

    void UpdateGPText()
    {
        if (gpText == null || playerStatus == null) return;

        gpText.text = "GP: " + playerStatus.CurrentGP;
    }

    // =====================================
    // ガチャ誘導UI
    // =====================================

    void UpdateGachaPromptUI()
    {
        if (hudPromptImage == null ||
            hudPromptTransform == null ||
            playerStatus == null)
        {
            return;
        }

        bool canGacha =
            currentState == GachaState.None && CanOpenGacha();

        if (canGacha)
        {
            float t = Mathf.PingPong(
                Time.unscaledTime * pulseSpeed,
                1f
            );

            hudPromptImage.color = Color.Lerp(
                Color.white,
                new Color(0.5f, 0.85f, 1f, 1f),
                t
            );

            float scale = Mathf.Lerp(
                1f,
                pulseScale,
                t
            );

            hudPromptTransform.localScale =
                hudPromptBaseScale * scale;
        }
        else
        {
            hudPromptImage.color = new Color(
                grayBrightness,
                grayBrightness,
                grayBrightness,
                1f
            );

            hudPromptTransform.localScale =
                hudPromptBaseScale;
        }
    }

    // =====================================
    // UI切り替え
    // =====================================

    void UpdateUIState(GachaState newState)
    {
        currentState = newState;

        if (hudPromptUI != null)
        {
            hudPromptUI.SetActive(
                currentState == GachaState.None
            );
        }

        bool showCards =
            currentState == GachaState.Selecting;

        SetCardActive(
            skill1UI,
            showCards && currentCandidates.Count >= 1
        );

        SetCardActive(
            skill2UI,
            showCards && currentCandidates.Count >= 2
        );

        SetCardActive(
            skill3UI,
            showCards && currentCandidates.Count >= 3
        );

        Time.timeScale =
            currentState == GachaState.None ? 1f : 0f;
    }

    void SetCardActive(SkillCardUI card, bool active)
    {
        if (card == null || card.cardObject == null) return;

        card.cardObject.SetActive(active);
    }

    void HideAllSkillCards()
    {
        SetCardActive(skill1UI, false);
        SetCardActive(skill2UI, false);
        SetCardActive(skill3UI, false);
    }

    // =====================================
    // ガチャ開始
    // =====================================

    void DrawGacha()
    {
        if (isDrawing) return;

        if (!CanOpenGacha())
        {
            Debug.Log("[Gacha] GPが足りません。");
            return;
        }

        // 全レアリティの未獲得スキルを確認
        List<SkillData> normalSkills =
            GetAvailableSkills(SkillRarity.N);

        List<SkillData> rareSkills =
            GetAvailableSkills(SkillRarity.R);

        List<SkillData> superRareSkills =
            GetAvailableSkills(SkillRarity.SR);

        List<SkillData> ultraRareSkills =
            GetAvailableSkills(SkillRarity.UR);

        // 抽選可能なレアリティだけで抽選する
        SkillRarity selectedRarity;

        if (!TryRollRarity(
            normalSkills,
            rareSkills,
            superRareSkills,
            ultraRareSkills,
            out selectedRarity))
        {
            Debug.LogWarning(
                "[Gacha] 抽選可能なスキルがありません。GPは消費しません。"
            );

            return;
        }

        // 選ばれたレアリティのスキルを取得
        List<SkillData> availableSkills =
            GetSkillsByRarity(
                selectedRarity,
                normalSkills,
                rareSkills,
                superRareSkills,
                ultraRareSkills
            );

        if (availableSkills.Count == 0)
        {
            Debug.LogError("[Gacha] 抽選候補がありません。");
            return;
        }

        // 3つのスキルを抽選
        List<SkillData> candidates =
            SelectThreeSkills(availableSkills);

        if (candidates.Count == 0)
        {
            Debug.LogWarning("[Gacha] スキル抽選に失敗しました。");
            return;
        }

        // 最後にGPを消費
        if (!playerStatus.TrySpendGatyaPoint(gachaCost))
        {
            Debug.Log("[Gacha] GPの消費に失敗しました。");
            return;
        }

        currentCandidates = candidates;

        selectedIndex = 0;
        lastHorizontalDirection = 0;

        Debug.Log(
            "[Gacha] レアリティ抽選結果：" + selectedRarity
        );

        foreach (SkillData data in currentCandidates)
        {
            Debug.Log(
                "[Gacha候補] " + data.skillName
            );
        }

        UpdateGPText();

        StartGachaEffect();
    }

    // =====================================
    // レアリティ抽選
    // =====================================

    bool TryRollRarity(
        List<SkillData> normalSkills,
        List<SkillData> rareSkills,
        List<SkillData> superRareSkills,
        List<SkillData> ultraRareSkills,
        out SkillRarity selectedRarity)
    {
        selectedRarity = SkillRarity.N;

        // スキルが存在するレアリティだけを登録
        List<SkillRarity> availableRarities =
            new List<SkillRarity>();

        List<float> availableRates =
            new List<float>();

        float totalRate = 0f;

        AddRarityIfAvailable(
            SkillRarity.N,
            normalSkills,
            normalRate,
            availableRarities,
            availableRates,
            ref totalRate
        );

        AddRarityIfAvailable(
            SkillRarity.R,
            rareSkills,
            rareRate,
            availableRarities,
            availableRates,
            ref totalRate
        );

        AddRarityIfAvailable(
            SkillRarity.SR,
            superRareSkills,
            superRareRate,
            availableRarities,
            availableRates,
            ref totalRate
        );

        AddRarityIfAvailable(
            SkillRarity.UR,
            ultraRareSkills,
            ultraRareRate,
            availableRarities,
            availableRates,
            ref totalRate
        );

        if (availableRarities.Count == 0 ||
            totalRate <= 0f)
        {
            return false;
        }

        // 残っているレアリティの確率を再計算して抽選
        float randomValue = Random.Range(0f, totalRate);

        float currentRate = 0f;

        for (int i = 0; i < availableRarities.Count; i++)
        {
            currentRate += availableRates[i];

            if (randomValue < currentRate)
            {
                selectedRarity = availableRarities[i];
                return true;
            }
        }

        selectedRarity =
            availableRarities[availableRarities.Count - 1];

        return true;
    }

    // =====================================
    // 抽選可能なレアリティを登録
    // =====================================

    void AddRarityIfAvailable(
        SkillRarity rarity,
        List<SkillData> skills,
        float rate,
        List<SkillRarity> rarities,
        List<float> rates,
        ref float totalRate)
    {
        // 未獲得スキルがなければ除外
        if (skills == null || skills.Count == 0)
        {
            Debug.Log(
                "[Gacha] " + rarity +
                " の未獲得スキルがありません。"
            );

            return;
        }

        // 排出率が0以下なら除外
        if (rate <= 0f) return;

        rarities.Add(rarity);
        rates.Add(rate);

        totalRate += rate;
    }

    // =====================================
    // レアリティ別スキル取得
    // =====================================

    List<SkillData> GetAvailableSkills(SkillRarity rarity)
    {
        List<SkillData> result =
            new List<SkillData>();

        foreach (SkillData data in skillDatabase)
        {
            if (data == null) continue;

            if (string.IsNullOrEmpty(data.skillId))
                continue;

            if (data.rarity != rarity)
                continue;

            if (ownedSkillIds.Contains(data.skillId))
                continue;

            if (!skillLookup.ContainsKey(data.skillId))
            {
                Debug.LogWarning(
                    "[Gacha] Playerにスキルがありません: "
                    + data.skillId
                );

                continue;
            }

            // drawWeightは新方式では使用しない
            result.Add(data);
        }

        return result;
    }

    // =====================================
    // 選択レアリティのスキルリスト取得
    // =====================================

    List<SkillData> GetSkillsByRarity(
        SkillRarity rarity,
        List<SkillData> normalSkills,
        List<SkillData> rareSkills,
        List<SkillData> superRareSkills,
        List<SkillData> ultraRareSkills)
    {
        switch (rarity)
        {
            case SkillRarity.N:
                return normalSkills;

            case SkillRarity.R:
                return rareSkills;

            case SkillRarity.SR:
                return superRareSkills;

            case SkillRarity.UR:
                return ultraRareSkills;

            default:
                return new List<SkillData>();
        }
    }

    // =====================================
    // 3つのスキルを重複なしで抽選
    // =====================================

    List<SkillData> SelectThreeSkills(
        List<SkillData> availableSkills)
    {
        List<SkillData> pool =
            new List<SkillData>(availableSkills);

        List<SkillData> selected =
            new List<SkillData>();

        int count = Mathf.Min(3, pool.Count);

        for (int i = 0; i < count; i++)
        {
            int randomIndex =
                Random.Range(0, pool.Count);

            selected.Add(pool[randomIndex]);

            pool.RemoveAt(randomIndex);
        }

        return selected;
    }

    // =====================================
    // ガチャ演出開始
    // =====================================

    void StartGachaEffect()
    {
        if (isDrawing) return;

        isDrawing = true;

        UpdateUIState(GachaState.Drawing);

        StartCoroutine(PlayGachaEffect());
    }

    // =====================================
    // 魔法陣演出
    // =====================================

    IEnumerator PlayGachaEffect()
    {
        Time.timeScale = 0f;

        if (magicCircleObject != null)
        {
            magicCircleObject.SetActive(true);

            if (magicCircleAnimator != null)
            {
                magicCircleAnimator.updateMode =
                    AnimatorUpdateMode.UnscaledTime;

                magicCircleAnimator.Play(
                    "MagicCircle_Enter",
                    0,
                    0f
                );

                yield return new WaitForSecondsRealtime(0.33f);

                magicCircleAnimator.Play(
                    "MagicCircle_Rotate",
                    0,
                    0f
                );

                yield return new WaitForSecondsRealtime(
                    Mathf.Max(0f, gachaEffectDuration - 0.33f)
                );
            }
            else
            {
                yield return new WaitForSecondsRealtime(
                    gachaEffectDuration
                );
            }

            magicCircleObject.SetActive(false);
        }
        else
        {
            Debug.LogWarning(
                "[Gacha] Magic Circle Objectが設定されていません。"
            );

            yield return new WaitForSecondsRealtime(
                gachaEffectDuration
            );
        }

        isDrawing = false;

        DisplaySkillCandidates();
    }

    // =====================================
    // 3つのスキルを表示
    // =====================================

    void DisplaySkillCandidates()
    {
        if (currentCandidates.Count == 0)
        {
            UpdateUIState(GachaState.None);
            return;
        }

        DisplayOneCard(skill1UI, 0);
        DisplayOneCard(skill2UI, 1);
        DisplayOneCard(skill3UI, 2);

        UpdateCardSelectionVisual();

        UpdateUIState(GachaState.Selecting);
    }

    // =====================================
    // 個別カード表示
    // =====================================

    void DisplayOneCard(SkillCardUI card, int index)
    {
        if (card == null || card.cardObject == null)
            return;

        if (index >= currentCandidates.Count)
        {
            card.cardObject.SetActive(false);
            return;
        }

        SkillData data = currentCandidates[index];

        card.cardObject.SetActive(true);

        if (card.skillImage != null)
        {
            card.skillImage.sprite = data.skillIcon;

            card.skillImage.enabled =
                data.skillIcon != null;
        }

        if (card.skillNameText != null)
        {
            card.skillNameText.text = data.skillName;
        }

        if (card.rarityText != null)
        {
            card.rarityText.text = data.rarity.ToString();
        }
    }

    // =====================================
    // スキル獲得
    // =====================================

    void AcquireSkill(SkillData data)
    {
        if (data == null) return;

        if (ownedSkillIds.Contains(data.skillId))
        {
            Debug.LogWarning(
                "[Gacha] すでに獲得済みです: " + data.skillId
            );

            return;
        }

        ISkillUnlockable skill;

        if (!skillLookup.TryGetValue(
            data.skillId,
            out skill))
        {
            Debug.LogError(
                "[Gacha] スキルが見つかりません: "
                + data.skillId
            );

            return;
        }

        ownedSkillIds.Add(data.skillId);

        skill.SetSkillUnlocked(true);

        Debug.Log(
            "[ガチャ結果] " + data.skillName + " を獲得！"
        );
    }

    // =====================================
    // スキル獲得確認
    // =====================================

    public bool HasSkill(string skillId)
    {
        return ownedSkillIds.Contains(skillId);
    }

    // =====================================
    // 獲得済みスキル数
    // =====================================

    public int GetOwnedSkillCount()
    {
        return ownedSkillIds.Count;
    }
}
