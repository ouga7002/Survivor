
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
        Selecting,
        ContinueSelecting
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

    // =====================================
    // UI設定
    // =====================================

    [Header("UIパネル設定")]
    [SerializeField] private GameObject hudPromptUI;

    [Header("3択スキルUI")]
    [SerializeField] private SkillCardUI skill1UI;
    [SerializeField] private SkillCardUI skill2UI;
    [SerializeField] private SkillCardUI skill3UI;

    [Header("ガチャ継続確認UI")]
    [SerializeField] private GameObject gachaContinueUI;

    [SerializeField] private Image drawAgainImage;
    [SerializeField] private Image stopImage;

    [Header("継続UIの選択演出")]
    [SerializeField]
    private Color selectedImageColor =
        new Color(1f, 0.85f, 0.3f, 1f);

    [SerializeField]
    private Color normalImageColor =
        new Color(0.45f, 0.45f, 0.45f, 1f);

    [SerializeField] private float selectedScale = 1.2f;
    [SerializeField] private float continuePulseSpeed = 5f;
    [SerializeField] private float continuePulseAmount = 0.08f;

    [Header("GP表示")]
    [SerializeField] private TextMeshProUGUI gpText;

    // =====================================
    // ガチャ設定
    // =====================================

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

    // =====================================
    // ガチャ演出設定
    // =====================================

    [Header("ガチャ演出設定")]
    [SerializeField] private GameObject magicCircleObject;
    [SerializeField] private Animator magicCircleAnimator;
    [SerializeField] private float gachaEffectDuration = 1.5f;

    // =====================================
    // HUD誘導UI設定
    // =====================================

    [Header("ガチャ誘導UI設定")]
    [SerializeField] private Image hudPromptImage;
    [SerializeField] private float pulseSpeed = 2f;
    [SerializeField] private float pulseScale = 1.05f;

    [Range(0f, 1f)]
    [SerializeField] private float grayBrightness = 0.35f;

    // =====================================
    // プレイヤー・スキルデータ
    // =====================================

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

    private Vector3 drawAgainBaseScale;
    private Vector3 stopBaseScale;

    private Dictionary<string, ISkillUnlockable> skillLookup =
        new Dictionary<string, ISkillUnlockable>();

    private HashSet<string> ownedSkillIds =
        new HashSet<string>();

    private List<SkillData> currentCandidates =
        new List<SkillData>();

    private int selectedIndex = 0;

    // 継続確認UI
    // 0 = もう一度引く
    // 1 = やめる
    private int continueSelectedIndex = 0;

    private bool isDrawing = false;

    private int lastHorizontalDirection = 0;
    private int lastVerticalDirection = 0;

    // =====================================
    // 初期設定
    // =====================================

    private void Awake()
    {
        FindPlayer();

        BuildSkillLookup();

        ResetAllSkills();

        SetupGachaPromptUI();

        SetupSkillCards();

        SetupContinueUI();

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

    private void FindPlayer()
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

    private void SetupGachaPromptUI()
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
            Debug.LogWarning(
                "[Gacha] HUDのImageが設定されていません。"
            );
        }
    }

    // =====================================
    // スキルカード初期設定
    // =====================================

    private void SetupSkillCards()
    {
        SetupOneCard(skill1UI);
        SetupOneCard(skill2UI);
        SetupOneCard(skill3UI);

        HideAllSkillCards();
    }

    private void SetupOneCard(SkillCardUI card)
    {
        if (card == null) return;

        if (card.cardObject != null)
        {
            card.originalScale =
                card.cardObject.transform.localScale;
        }

        if (card.skillImage == null)
        {
            Debug.LogWarning(
                "[Gacha] SkillImageが未設定です。"
            );
        }

        if (card.skillNameText == null)
        {
            Debug.LogWarning(
                "[Gacha] SkillNameTextが未設定です。"
            );
        }
    }

    // =====================================
    // 継続確認UI初期設定
    // =====================================

    private void SetupContinueUI()
    {
        if (gachaContinueUI != null)
        {
            gachaContinueUI.SetActive(false);
        }

        if (drawAgainImage != null)
        {
            drawAgainBaseScale =
                drawAgainImage.transform.localScale;
        }
        else
        {
            Debug.LogWarning(
                "[Gacha] DrawAgainImageが設定されていません。"
            );
        }

        if (stopImage != null)
        {
            stopBaseScale =
                stopImage.transform.localScale;
        }
        else
        {
            Debug.LogWarning(
                "[Gacha] StopImageが設定されていません。"
            );
        }

        UpdateContinueSelectionVisual();
    }

    // =====================================
    // スキル自動登録
    // =====================================

    private void BuildSkillLookup()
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
                    "[Gacha] スキルIDが重複しています: " +
                    skill.SkillId
                );

                continue;
            }

            skillLookup.Add(skill.SkillId, skill);

            Debug.Log(
                "[Gacha] スキル登録: " + skill.SkillId
            );
        }
    }

    // =====================================
    // スキル初期化
    // =====================================

    private void ResetAllSkills()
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

    private void Update()
    {
        UpdateGPText();

        UpdateGachaPromptUI();

        // ガチャ演出中
        if (currentState == GachaState.Drawing)
        {
            return;
        }

        // スキル選択中
        if (currentState == GachaState.Selecting)
        {
            UpdateSkillSelectionInput();
            return;
        }

        // 継続確認中
        if (currentState == GachaState.ContinueSelecting)
        {
            UpdateContinueSelectionInput();
            return;
        }

        // 通常プレイ中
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

    private void UpdateSkillSelectionInput()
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

        if (Input.GetKeyDown(KeyCode.Return) ||
            Input.GetKeyDown(KeyCode.KeypadEnter) ||
            Input.GetButtonDown("Fire1"))
        {
            ConfirmSelection();
        }
    }

    // =====================================
    // 継続確認UIの入力
    // =====================================

    private void UpdateContinueSelectionInput()
    {
        bool keyboardMoved = false;

        // 上キー：もう一度引く
        if (Input.GetKeyDown(KeyCode.UpArrow))
        {
            SetContinueSelection(0);
            keyboardMoved = true;
        }
        // 下キー：やめる
        else if (Input.GetKeyDown(KeyCode.DownArrow))
        {
            SetContinueSelection(1);
            keyboardMoved = true;
        }

        // スティック・十字キーの上下
        float vertical = Input.GetAxisRaw("Vertical");

        int currentDirection = 0;

        if (vertical > 0.5f)
        {
            currentDirection = 1;
        }
        else if (vertical < -0.5f)
        {
            currentDirection = -1;
        }

        if (!keyboardMoved &&
            currentDirection != 0 &&
            lastVerticalDirection == 0)
        {
            if (currentDirection > 0)
            {
                SetContinueSelection(0);
            }
            else
            {
                SetContinueSelection(1);
            }
        }

        lastVerticalDirection = currentDirection;

        // 決定
        if (Input.GetKeyDown(KeyCode.Return) ||
            Input.GetKeyDown(KeyCode.KeypadEnter) ||
            Input.GetButtonDown("Fire1"))
        {
            ConfirmContinueSelection();
        }
    }

    // =====================================
    // 継続UIの選択変更
    // =====================================

    private void SetContinueSelection(int index)
    {
        continueSelectedIndex = Mathf.Clamp(index, 0, 1);

        UpdateContinueSelectionVisual();
    }

    // =====================================
    // 継続UIの画像演出
    // =====================================

    private void UpdateContinueSelectionVisual()
    {
        UpdateContinueImageVisual(
            drawAgainImage,
            drawAgainBaseScale,
            continueSelectedIndex == 0
        );

        UpdateContinueImageVisual(
            stopImage,
            stopBaseScale,
            continueSelectedIndex == 1
        );
    }

    private void UpdateContinueImageVisual(
        Image targetImage,
        Vector3 baseScale,
        bool selected)
    {
        if (targetImage == null) return;

        if (selected)
        {
            // 点滅
            float pulse = Mathf.PingPong(
                Time.unscaledTime * continuePulseSpeed,
                continuePulseAmount
            );

            // 明るくする
            targetImage.color = selectedImageColor;

            // 拡大する
            targetImage.transform.localScale =
                baseScale * (selectedScale + pulse);
        }
        else
        {
            // 暗くする
            targetImage.color = normalImageColor;

            // 元の大きさに戻す
            targetImage.transform.localScale = baseScale;
        }
    }

    // =====================================
    // 継続UIの決定
    // =====================================

    private void ConfirmContinueSelection()
    {
        if (currentState != GachaState.ContinueSelecting)
            return;

        // もう一度引く
        if (continueSelectedIndex == 0)
        {
            if (CanOpenGacha())
            {
                DrawGacha();
            }
            else
            {
                Debug.Log("[Gacha] GPが足りません。");
                FinishGacha();
            }
        }
        // やめる
        else
        {
            FinishGacha();
        }
    }

    // =====================================
    // 選択カード変更
    // =====================================

    private void MoveSelection(int direction)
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

    private void UpdateCardSelectionVisual()
    {
        UpdateOneCardSelection(skill1UI, 0);
        UpdateOneCardSelection(skill2UI, 1);
        UpdateOneCardSelection(skill3UI, 2);
    }

    private void UpdateOneCardSelection(
        SkillCardUI card,
        int index)
    {
        if (card == null || card.cardObject == null) return;

        if (index >= currentCandidates.Count)
        {
            card.cardObject.transform.localScale =
                card.originalScale;

            return;
        }

        float scale = index == selectedIndex ? 1.12f : 1f;

        card.cardObject.transform.localScale =
            card.originalScale * scale;
    }

    // =====================================
    // スキル選択確定
    // =====================================

    private void ConfirmSelection()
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

        UpdateGPText();

        // GPが残っていれば継続確認
        if (CanOpenGacha())
        {
            OpenContinueUI();
        }
        else
        {
            FinishGacha();
        }
    }

    // =====================================
    // 継続確認UIを表示
    // =====================================

    private void OpenContinueUI()
    {
        continueSelectedIndex = 0;

        lastVerticalDirection = 0;

        UpdateContinueSelectionVisual();

        UpdateUIState(GachaState.ContinueSelecting);

        Debug.Log(
            "[Gacha] もう一度引くか選択してください。"
        );
    }

    // =====================================
    // ガチャ終了
    // =====================================

    private void FinishGacha()
    {
        currentCandidates.Clear();

        HideAllSkillCards();

        UpdateUIState(GachaState.None);

        UpdateGPText();

        UpdateGachaPromptUI();

        Debug.Log("[Gacha] ガチャを終了しました。");
    }

    // =====================================
    // ガチャ可能か確認
    // =====================================

    private bool CanOpenGacha()
    {
        if (playerStatus == null) return false;

        return playerStatus.CurrentGP >= gachaCost;
    }

    // =====================================
    // GP表示
    // =====================================

    private void UpdateGPText()
    {
        if (gpText == null || playerStatus == null) return;

        gpText.text = "GP: " + playerStatus.CurrentGP;
    }

    // =====================================
    // ガチャ誘導UI
    // =====================================

    private void UpdateGachaPromptUI()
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

            float scale = Mathf.Lerp(1f, pulseScale, t);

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

    private void UpdateUIState(GachaState newState)
    {
        currentState = newState;

        // HUD
        if (hudPromptUI != null)
        {
            hudPromptUI.SetActive(
                currentState == GachaState.None
            );
        }

        // 3択スキルUI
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

        // 継続確認UI
        if (gachaContinueUI != null)
        {
            gachaContinueUI.SetActive(
                currentState == GachaState.ContinueSelecting
            );
        }

        // ゲーム停止・再開
        Time.timeScale =
            currentState == GachaState.None ? 1f : 0f;
    }

    private void SetCardActive(
        SkillCardUI card,
        bool active)
    {
        if (card == null || card.cardObject == null) return;

        card.cardObject.SetActive(active);
    }

    private void HideAllSkillCards()
    {
        SetCardActive(skill1UI, false);
        SetCardActive(skill2UI, false);
        SetCardActive(skill3UI, false);
    }

    // =====================================
    // ガチャ開始
    // =====================================

    private void DrawGacha()
    {
        if (isDrawing) return;

        if (!CanOpenGacha())
        {
            Debug.Log("[Gacha] GPが足りません。");
            FinishGacha();
            return;
        }

        List<SkillData> normalSkills =
            GetAvailableSkills(SkillRarity.N);

        List<SkillData> rareSkills =
            GetAvailableSkills(SkillRarity.R);

        List<SkillData> superRareSkills =
            GetAvailableSkills(SkillRarity.SR);

        List<SkillData> ultraRareSkills =
            GetAvailableSkills(SkillRarity.UR);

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

            FinishGacha();
            return;
        }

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
            FinishGacha();
            return;
        }

        List<SkillData> candidates =
            SelectThreeSkills(availableSkills);

        if (candidates.Count == 0)
        {
            Debug.LogWarning("[Gacha] スキル抽選に失敗しました。");
            FinishGacha();
            return;
        }

        // GP消費
        if (!playerStatus.TrySpendGatyaPoint(gachaCost))
        {
            Debug.Log("[Gacha] GPの消費に失敗しました。");
            FinishGacha();
            return;
        }

        currentCandidates = candidates;

        selectedIndex = 0;
        lastHorizontalDirection = 0;
        lastVerticalDirection = 0;

        Debug.Log(
            "[Gacha] レアリティ抽選結果：" + selectedRarity
        );

        foreach (SkillData data in currentCandidates)
        {
            Debug.Log("[Gacha候補] " + data.skillName);
        }

        UpdateGPText();

        StartGachaEffect();
    }

    // =====================================
    // レアリティ抽選
    // =====================================

    private bool TryRollRarity(
        List<SkillData> normalSkills,
        List<SkillData> rareSkills,
        List<SkillData> superRareSkills,
        List<SkillData> ultraRareSkills,
        out SkillRarity selectedRarity)
    {
        selectedRarity = SkillRarity.N;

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

        if (availableRarities.Count == 0 || totalRate <= 0f)
        {
            return false;
        }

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

    private void AddRarityIfAvailable(
        SkillRarity rarity,
        List<SkillData> skills,
        float rate,
        List<SkillRarity> rarities,
        List<float> rates,
        ref float totalRate)
    {
        if (skills == null || skills.Count == 0)
        {
            Debug.Log(
                "[Gacha] " + rarity +
                " の抽選可能なスキルがありません。"
            );

            return;
        }

        if (rate <= 0f) return;

        rarities.Add(rarity);
        rates.Add(rate);

        totalRate += rate;
    }

    // =====================================
    // レアリティ別スキル取得
    // =====================================

    private List<SkillData> GetAvailableSkills(SkillRarity rarity)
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

            if (!skillLookup.TryGetValue(
                data.skillId,
                out ISkillUnlockable skill))
            {
                Debug.LogWarning(
                    "[Gacha] Playerにスキルがありません: " +
                    data.skillId
                );

                continue;
            }

            // 未取得なら抽選候補
            if (!ownedSkillIds.Contains(data.skillId))
            {
                result.Add(data);
                continue;
            }

            // 取得済みならレベルアップ可能か確認
            ILevelableSkill levelable =
                skill as ILevelableSkill;

            if (levelable == null)
                continue;

            if (levelable.CurrentLevel < levelable.MaxLevel)
            {
                result.Add(data);
            }
        }

        return result;
    }

    // =====================================
    // 選択レアリティのスキルリスト取得
    // =====================================

    private List<SkillData> GetSkillsByRarity(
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

    private List<SkillData> SelectThreeSkills(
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

    private void StartGachaEffect()
    {
        if (isDrawing) return;

        isDrawing = true;

        UpdateUIState(GachaState.Drawing);

        StartCoroutine(PlayGachaEffect());
    }

    // =====================================
    // 魔法陣演出
    // =====================================

    private IEnumerator PlayGachaEffect()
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

    private void DisplaySkillCandidates()
    {
        if (currentCandidates.Count == 0)
        {
            FinishGacha();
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

    private void DisplayOneCard(SkillCardUI card, int index)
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
            string displayName = data.skillName;

            if (skillLookup.TryGetValue(
                data.skillId,
                out ISkillUnlockable skill))
            {
                if (ownedSkillIds.Contains(data.skillId))
                {
                    ILevelableSkill levelable =
                        skill as ILevelableSkill;

                    if (levelable != null)
                    {
                        displayName +=
                            "\nLv." + levelable.CurrentLevel +
                            " → Lv." + (levelable.CurrentLevel + 1);
                    }
                }
                else
                {
                    displayName += "\nNEW";
                }
            }

            card.skillNameText.text = displayName;
        }

        if (card.rarityText != null)
        {
            card.rarityText.text = data.rarity.ToString();
        }
    }

    // =====================================
    // スキル獲得・レベルアップ
    // =====================================

    private void AcquireSkill(SkillData data)
    {
        if (data == null) return;

        if (!skillLookup.TryGetValue(
            data.skillId,
            out ISkillUnlockable skill))
        {
            Debug.LogError(
                "[Gacha] スキルが見つかりません: " +
                data.skillId
            );

            return;
        }

        // 取得済みの場合
        if (ownedSkillIds.Contains(data.skillId))
        {
            ILevelableSkill levelable =
                skill as ILevelableSkill;

            if (levelable == null)
            {
                Debug.LogWarning(
                    "[Gacha] このスキルはレベルアップに対応していません: " +
                    data.skillId
                );

                return;
            }

            int beforeLevel = levelable.CurrentLevel;

            if (levelable.LevelUp())
            {
                Debug.Log(
                    "[ガチャ結果] " +
                    data.skillName +
                    " Lv." + beforeLevel +
                    " → Lv." + levelable.CurrentLevel
                );
            }
            else
            {
                Debug.Log(
                    "[Gacha] 最大レベルに達しています: " +
                    data.skillName
                );
            }

            return;
        }

        // 初めて取得する場合
        skill.SetSkillUnlocked(true);

        ownedSkillIds.Add(data.skillId);

        Debug.Log(
            "[ガチャ結果] " + data.skillName + " を獲得！"
        );

        ILevelableSkill newLevelable =
            skill as ILevelableSkill;

        if (newLevelable != null)
        {
            Debug.Log(
                "[スキルレベル] " +
                data.skillName +
                " Lv." + newLevelable.CurrentLevel +
                " / Lv." + newLevelable.MaxLevel
            );
        }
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

    // =====================================
    // スキルレベル取得
    // =====================================

    public int GetSkillLevel(string skillId)
    {
        if (!skillLookup.TryGetValue(
            skillId,
            out ISkillUnlockable skill))
        {
            return 0;
        }

        ILevelableSkill levelable =
            skill as ILevelableSkill;

        if (levelable == null)
            return 0;

        return levelable.CurrentLevel;
    }
}
