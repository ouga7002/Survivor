
using UnityEngine;

public class GuitarSkill : MonoBehaviour, ISkillUnlockable
{
    [Header("Prefab")]
    [SerializeField] private GameObject guitarPrefab;
    [SerializeField] private GameObject wavePrefab;

    [Header("ギターの位置")]
    [SerializeField] private Transform guitarHoldPoint;
    [SerializeField] private Vector3 guitarLocalPosition;
    [SerializeField] private Vector3 guitarLocalRotation;

    [Header("攻撃設定")]
    [SerializeField] private float damage = 10f;
    [SerializeField] private float attackInterval = 2f;

    [Header("時間設定")]
    [SerializeField] private float activeDuration = 10f;
    [SerializeField] private float cooldown = 6f;

    [Header("効果音")]
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip guitarSound;

    private bool isUnlocked = false;
    private bool isActive = false;

    private float activeTimer = 0f;
    private float attackTimer = 0f;
    private float cooldownTimer = 0f;

    private GameObject guitarInstance;

    public string SkillId => "guitar";

    private void Awake()
    {
        if (audioSource == null)
        {
            audioSource = GetComponent<AudioSource>();
        }
    }

    private void Update()
    {
        if (!isUnlocked)
        {
            return;
        }

        // スキル発動中
        if (isActive)
        {
            activeTimer += Time.deltaTime;

            if (activeTimer >= activeDuration)
            {
                EndActivePhase();
                return;
            }

            attackTimer += Time.deltaTime;

            if (attackTimer >= attackInterval)
            {
                attackTimer -= attackInterval;
                PlayGuitar();
            }
        }
        // クールタイム中
        else
        {
            cooldownTimer += Time.deltaTime;

            if (cooldownTimer >= cooldown)
            {
                StartActivePhase();
            }
        }
    }

    private void StartActivePhase()
    {
        isActive = true;

        activeTimer = 0f;
        attackTimer = 0f;

        // ギターを装備
        Transform parent = guitarHoldPoint != null
            ? guitarHoldPoint
            : transform;

        if (guitarPrefab != null)
        {
            guitarInstance = Instantiate(guitarPrefab, parent);

            guitarInstance.transform.localPosition = guitarLocalPosition;
            guitarInstance.transform.localRotation =
                Quaternion.Euler(guitarLocalRotation);
        }

        // 発動直後に1回攻撃
        PlayGuitar();
    }

    private void PlayGuitar()
    {
        // 効果音を再生
        if (audioSource != null && guitarSound != null)
        {
            audioSource.PlayOneShot(guitarSound);
        }

        // 音波を生成
        if (wavePrefab != null)
        {
            GameObject wave = Instantiate(
                wavePrefab,
                transform.position,
                Quaternion.identity
            );

            GuitarWave guitarWave = wave.GetComponent<GuitarWave>();

            if (guitarWave != null)
            {
                guitarWave.Initialize(damage);
            }
        }
    }

    private void EndActivePhase()
    {
        isActive = false;
        cooldownTimer = 0f;

        // ギターを非表示にする
        if (guitarInstance != null)
        {
            Destroy(guitarInstance);
            guitarInstance = null;
        }
    }

    public void SetSkillUnlocked(bool unlocked)
    {
        isUnlocked = unlocked;

        if (isUnlocked && !isActive)
        {
            StartActivePhase();
        }
        else if (!isUnlocked)
        {
            isActive = false;
            activeTimer = 0f;
            attackTimer = 0f;
            cooldownTimer = 0f;

            if (guitarInstance != null)
            {
                Destroy(guitarInstance);
                guitarInstance = null;
            }
        }
    }
}
