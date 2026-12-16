
using System.Collections;
using UnityEngine;

public class DevilContractSkill : MonoBehaviour, ISkillUnlockable
{
    [Header("抽選設定")]
    [SerializeField] private float rollInterval = 15f;
    [SerializeField] private float effectDuration = 5f;

    [Header("効果倍率")]
    [SerializeField] private float berserkAttackSpeed = 2f;
    [SerializeField] private float berserkAttackPower = 2f;
    [SerializeField] private float blessingMoveSpeed = 2f;
    [SerializeField] private float blessingAttackPower = 0.5f;
    [SerializeField] private float hpReductionPercent = 10f;

    [Header("発動テキスト")]
    [SerializeField] private TMPro.TextMeshProUGUI effectText;
    [SerializeField] private float textDuration = 2f;

    private Coroutine textCoroutine;

    private PlayerStatus playerStatus;
    private PlayerController playerController;

    private Coroutine contractCoroutine;
    private bool isUnlocked = false;

    public string SkillId => "devil_contract";

    void Awake()
    {
        playerStatus = GetComponent<PlayerStatus>();
        playerController = GetComponent<PlayerController>();
    }

    // =====================================
    // スキル解放・解除
    // =====================================

    public void SetSkillUnlocked(bool unlocked)
    {
        isUnlocked = unlocked;

        if (contractCoroutine != null)
        {
            StopCoroutine(contractCoroutine);
            contractCoroutine = null;
        }

        ResetEffects();

        if (isUnlocked)
        {
            contractCoroutine = StartCoroutine(ContractRoutine());
            Debug.Log("悪魔の契約が発動しました");
        }
    }

    // =====================================
    // 抽選処理
    // =====================================

    IEnumerator ContractRoutine()
    {
        while (isUnlocked)
        {
            // 次の抽選まで待機
            yield return new WaitForSeconds(rollInterval);

            if (!isUnlocked) yield break;

            int effect = Random.Range(0, 6);

            Debug.Log($"悪魔の契約：抽選結果 {effect + 1}");

            bool hasDuration = ApplyRandomEffect(effect);

            if (hasDuration)
            {
                yield return new WaitForSeconds(effectDuration);

                ResetEffects();

                // 次の抽選までの残り時間
                yield return new WaitForSeconds(
                    Mathf.Max(0f, rollInterval - effectDuration)
                );
            }
        }
    }

    // =====================================
    // 発動内容を画面に表示
    // =====================================

    void ShowEffectText(string message)
    {
        if (effectText == null) return;

        if (textCoroutine != null)
        {
            StopCoroutine(textCoroutine);
        }

        textCoroutine = StartCoroutine(ShowEffectTextRoutine(message));
    }

    IEnumerator ShowEffectTextRoutine(string message)
    {
        effectText.text = message;
        effectText.gameObject.SetActive(true);

        yield return new WaitForSeconds(textDuration);

        effectText.gameObject.SetActive(false);

        textCoroutine = null;
    }

    // =====================================
    // ランダム効果の適用
    // =====================================

    bool ApplyRandomEffect(int effect)
    {
        switch (effect)
        {
            // ① 悪魔の加護：5秒間無敵
            case 0:
                playerStatus.SetInvincible(true);
                ShowEffectText("悪魔の加護！\n5秒間、無敵状態！");
                Debug.Log("悪魔の加護：5秒間無敵！");
                return true;

            // ② 狂戦士化：5秒間、初期武器の攻撃速度2倍
            case 1:
                playerStatus.SetAttackSpeedMultiplier(berserkAttackSpeed);
                ShowEffectText("悪魔の手助け！\n5秒間、攻撃速度大幅UP！");
                Debug.Log("狂戦士化：攻撃速度アップ！");
                return true;

            // ③ 悪魔の鎖：5秒間移動不能
            case 2:
                playerController.SetMovementEnabled(false);
                ShowEffectText("悪魔の鎖！\n5秒間、動けない！");
                Debug.Log("悪魔の鎖：移動不能！");
                return true;

            // ④ 魂の代償：最大HPの10%減少
            case 3:
                playerStatus.ReduceCurrentHpByMaxHpPercent(hpReductionPercent);
                ShowEffectText("悪魔の呪い！\nHPを失う！");
                Debug.Log("魂の代償：HPを消費！");
                return false;

            // ⑤ 魂の暴走：攻撃力2倍＋最大HPの10%減少
            case 4:
                playerStatus.SetContractAttackMultiplier(berserkAttackPower);
                playerStatus.ReduceCurrentHpByMaxHpPercent(hpReductionPercent);
                ShowEffectText("悪魔の誘い！\nHPを犠牲に攻撃力上昇！");
                Debug.Log("魂の暴走：攻撃力アップ！");
                return true;

            // ⑥ 悪魔の祝福：移動速度2倍＋攻撃力半減
            case 5:
                playerStatus.SetMoveSpeedMultiplier(blessingMoveSpeed);
                playerStatus.SetContractAttackMultiplier(blessingAttackPower);
                ShowEffectText("悪魔の祝福！\n5秒間、攻撃力の代わりに移動速度UP！");
                Debug.Log("悪魔の祝福：移動速度アップ！");
                return true;
        }

        return false;
    }

    // =====================================
    // 効果を初期状態に戻す
    // =====================================

    void ResetEffects()
    {
        if (playerStatus != null)
        {
            playerStatus.SetInvincible(false);
            playerStatus.SetAttackSpeedMultiplier(1f);
            playerStatus.SetContractAttackMultiplier(1f);
            playerStatus.SetMoveSpeedMultiplier(1f);
        }

        if (playerController != null)
        {
            playerController.SetMovementEnabled(true);
        }
    }

    void OnDisable()
    {
        isUnlocked = false;

        if (contractCoroutine != null)
        {
            StopCoroutine(contractCoroutine);
            contractCoroutine = null;
        }

        ResetEffects();
    }
}

