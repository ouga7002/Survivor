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
        ResultScreen
    }

    [Header("UIパネル設定")]
    [SerializeField] private GameObject hudPromptUI;
    [SerializeField] private GameObject skillResultUI;

    [Header("UIテキスト・画像設定")]
    [SerializeField] private TextMeshProUGUI resultText;
    [SerializeField] private Image resultSkillImage;
    [SerializeField] private TextMeshProUGUI gpText;

    [Header("ガチャ設定")]
    [SerializeField] private int gachaCost = 100;

    [Tooltip("結果画面を表示する時間")]
    [SerializeField] private float resultDisplayDuration = 3f;

    [Header("ガチャ演出設定")]
    [SerializeField] private GameObject magicCircleObject;
    [SerializeField] private Animator magicCircleAnimator;

    [Tooltip("ガチャ演出の再生時間")]
    [SerializeField] private float gachaEffectDuration = 1.5f;

    private bool isDrawing = false;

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

    private GachaState currentState = GachaState.None;

    private PlayerStatus playerStatus;

    private Vector3 hudPromptBaseScale;
    private Transform hudPromptTransform;

    private float resultTimer = 0f;

    private Dictionary<string, ISkillUnlockable> skillLookup =
        new Dictionary<string, ISkillUnlockable>();

    private HashSet<string> ownedSkillIds =
        new HashSet<string>();

    // =====================================
    // 初期設定
    // =====================================

    void Awake()
    {
        FindPlayer();

        BuildSkillLookup();

        ResetAllSkills();

        SetupGachaPromptUI();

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
    // ガチャUI初期設定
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

        // 結果画面中
        if (currentState == GachaState.ResultScreen)
        {
            resultTimer -= Time.unscaledDeltaTime;

            if (resultTimer <= 0f)
            {
                UpdateUIState(GachaState.None);
            }

            return;
        }

        // 演出中は再抽選しない
        if (isDrawing)
        {
            return;
        }

        // プレイ中のガチャ操作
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
    // ガチャ可能か確認
    // =====================================

    bool CanOpenGacha()
    {
        if (playerStatus == null) return false;

        return playerStatus.CurrentGP >= gachaCost;
    }

    // =====================================
    // GP表示更新
    // =====================================

    void UpdateGPText()
    {
        if (gpText == null || playerStatus == null) return;

        gpText.text = "GP: " + playerStatus.CurrentGP;
    }

    // =====================================
    // ガチャ誘導UI更新
    // =====================================

    void UpdateGachaPromptUI()
    {
        if (hudPromptImage == null ||
            hudPromptTransform == null ||
            playerStatus == null)
        {
            return;
        }

        bool canGacha = CanOpenGacha();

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

        if (skillResultUI != null)
        {
            skillResultUI.SetActive(
                currentState == GachaState.ResultScreen
            );
        }

        Time.timeScale =
            currentState == GachaState.None ? 1f : 0f;
    }

    // =====================================
    // ガチャ抽選
    // =====================================

    void DrawGacha()
    {
        if (isDrawing) return;

        if (!CanOpenGacha())
        {
            Debug.Log("[Gacha] GPが足りません。");
            return;
        }

        List<SkillData> availableSkills =
            new List<SkillData>();

        float totalWeight = 0f;

        foreach (SkillData data in skillDatabase)
        {
            if (data == null) continue;

            if (string.IsNullOrEmpty(data.skillId))
                continue;

            if (ownedSkillIds.Contains(data.skillId))
                continue;

            if (data.drawWeight <= 0f)
                continue;

            if (!skillLookup.ContainsKey(data.skillId))
            {
                Debug.LogWarning(
                    "[Gacha] Playerにスキルがありません: "
                    + data.skillId
                );
                continue;
            }

            availableSkills.Add(data);
            totalWeight += data.drawWeight;
        }

        // 抽選可能なスキルがない場合
        if (availableSkills.Count == 0 || totalWeight <= 0f)
        {
            StartGachaEffect(
                "すべてのスキルを獲得済み！",
                null
            );

            return;
        }

        // GP消費
        if (!playerStatus.TrySpendGatyaPoint(gachaCost))
        {
            Debug.Log("[Gacha] GPの消費に失敗しました。");
            return;
        }

        // 重み付きランダム抽選
        float randomValue = Random.Range(0f, totalWeight);

        float currentWeight = 0f;

        SkillData selectedSkill = null;

        foreach (SkillData data in availableSkills)
        {
            currentWeight += data.drawWeight;

            if (randomValue < currentWeight)
            {
                selectedSkill = data;
                break;
            }
        }

        if (selectedSkill == null)
        {
            selectedSkill =
                availableSkills[availableSkills.Count - 1];
        }

        AcquireSkill(selectedSkill);

        UpdateGPText();
    }

    // =====================================
    // スキル獲得
    // =====================================

    void AcquireSkill(SkillData data)
    {
        if (data == null) return;

        ISkillUnlockable skill;

        if (!skillLookup.TryGetValue(data.skillId, out skill))
        {
            Debug.LogError(
                "[Gacha] スキルが見つかりません: " + data.skillId
            );
            return;
        }

        ownedSkillIds.Add(data.skillId);

        skill.SetSkillUnlocked(true);

        // 抽選結果を確定してから演出を開始
        StartGachaEffect(
            data.skillName + " を獲得した！",
            data.skillIcon
        );

        Debug.Log("[ガチャ結果] " + data.skillName + " を獲得！");
    }

    // =====================================
    // ガチャ演出開始
    // =====================================

    void StartGachaEffect(string message, Sprite icon)
    {
        if (isDrawing) return;

        isDrawing = true;

        StartCoroutine(
            PlayGachaEffectAndShowResult(message, icon)
        );
    }

    // =====================================
    // 魔法陣演出再生
    // =====================================

    IEnumerator PlayGachaEffectAndShowResult(
        string message,
        Sprite icon)
    {
        // ガチャ演出開始時にゲーム全体を停止
        Time.timeScale = 0f;

        if (magicCircleObject != null &&
            magicCircleAnimator != null)
        {
            magicCircleObject.SetActive(true);

            // 時間停止中でもアニメーションを再生できるようにする
            magicCircleAnimator.updateMode =
                AnimatorUpdateMode.UnscaledTime;

            // 拡大アニメーションを最初から再生
            magicCircleAnimator.Play(
                "MagicCircle_Enter",
                0,
                0f
            );

            // 拡大アニメーションの再生時間
            yield return new WaitForSecondsRealtime(0.33f);

            // 回転アニメーションを最初から再生
            magicCircleAnimator.Play(
                "MagicCircle_Rotate",
                0,
                0f
            );

            // 残りの演出時間を待つ
            yield return new WaitForSecondsRealtime(
                Mathf.Max(0f, gachaEffectDuration - 0.33f)
            );

            magicCircleObject.SetActive(false);
        }
        else
        {
            Debug.LogWarning(
                "[Gacha] 魔法陣のGameObjectまたはAnimatorが未設定です。"
            );
        }

        isDrawing = false;

        // 演出終了後に結果を表示
        ShowResult(message, icon);
    }

    // =====================================
    // 結果画面表示
    // =====================================

    void ShowResult(string message, Sprite icon)
    {
        if (resultText != null)
        {
            resultText.text = message;
        }

        if (resultSkillImage != null)
        {
            resultSkillImage.sprite = icon;
            resultSkillImage.gameObject.SetActive(icon != null);
        }

        resultTimer = resultDisplayDuration;

        UpdateUIState(GachaState.ResultScreen);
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