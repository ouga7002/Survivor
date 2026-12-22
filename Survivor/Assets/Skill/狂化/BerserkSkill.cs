using System.Collections;
using UnityEngine;

public class BerserkSkill : MonoBehaviour, ISkillUnlockable
{
    [Header("狂化設定")]
    [SerializeField] private float berserkDuration = 10f;
    [SerializeField] private float cooldownDuration = 10f;
    [SerializeField] private float attackSpeedMultiplier = 2f;
    [SerializeField] private float hpCost = 3f;
    [SerializeField] private float hpCostInterval = 1f;

    [Header("狂化エフェクト")]
    [SerializeField] private GameObject berserkEffectPrefab;
    [SerializeField] private Vector3 effectPosition = Vector3.zero;

    private PlayerStatus playerStatus;
    private GameObject berserkEffectInstance;
    private bool isUnlocked = false;

    public string SkillId => "berserk";

    private void Awake()
    {
        playerStatus = GetComponent<PlayerStatus>();

        // エフェクトPrefabを生成
        if (berserkEffectPrefab != null)
        {
            berserkEffectInstance = Instantiate(
                berserkEffectPrefab,
                transform
            );

            berserkEffectInstance.transform.localPosition = effectPosition;
            berserkEffectInstance.transform.localRotation = Quaternion.identity;
            berserkEffectInstance.SetActive(false);
        }
    }

    public void SetSkillUnlocked(bool unlocked)
    {
        if (!unlocked || isUnlocked)
            return;

        isUnlocked = true;
        StartCoroutine(BerserkLoop());
    }

    private IEnumerator BerserkLoop()
    {
        while (true)
        {
            // 狂化開始
            playerStatus.SetAttackSpeedMultiplier(attackSpeedMultiplier);

            if (berserkEffectInstance != null)
                berserkEffectInstance.SetActive(true);

            float elapsedTime = 0f;

            // 狂化中は1秒ごとにHPを変動させる
            while (elapsedTime < berserkDuration)
            {
                yield return new WaitForSeconds(hpCostInterval);

                elapsedTime += hpCostInterval;

                if (playerStatus == null)
                    yield break;

                playerStatus.TakeDamage(hpCost);

                if (playerStatus.CurrentHp <= 0f)
                    yield break;
            }

            // 狂化終了
            playerStatus.SetAttackSpeedMultiplier(1f);

            if (berserkEffectInstance != null)
                berserkEffectInstance.SetActive(false);

            // リキャスト
            yield return new WaitForSeconds(cooldownDuration);
        }
    }

    private void OnDisable()
    {
        if (playerStatus != null)
            playerStatus.SetAttackSpeedMultiplier(1f);

        if (berserkEffectInstance != null)
            berserkEffectInstance.SetActive(false);
    }
}

