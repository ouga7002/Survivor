
using UnityEngine;
using System.Collections;

public class Cybele : MonoBehaviour, ISkillUnlockable, ILevelableSkill
{
    public string SkillId => "cybele";

    // ==============================
    // レベル設定
    // ==============================

    [Header("スキルレベル設定")]

    [SerializeField] private int maxLevel = 3;

    private int currentLevel = 0;

    public int CurrentLevel => currentLevel;
    public int MaxLevel => maxLevel;

    [Header("レベル別効果範囲")]
    [SerializeField] private float level1SearchRadius = 10f;
    [SerializeField] private float level2SearchRadius = 15f;
    [SerializeField] private float level3SearchRadius = 20f;

    [Header("レベル別石化時間")]
    [SerializeField] private float level1PetrifyDuration = 3f;
    [SerializeField] private float level2PetrifyDuration = 3f;
    [SerializeField] private float level3PetrifyDuration = 5f;

    // ==============================
    // 参照設定
    // ==============================

    [Header("参照設定")]
    [SerializeField] private Transform player;
    [SerializeField] private Transform aimCursor;

    // ==============================
    // スキル設定
    // ==============================

    [Header("スキル設定")]

    [SerializeField] private float searchRadius = 10f;

    [SerializeField] private float petrifyDuration = 3f;

    [SerializeField] private float coolDownDuration = 8f;

    // ==============================
    // 魔眼エフェクト設定
    // ==============================

    [Header("魔眼エフェクト設定")]

    [SerializeField] private Sprite[] effectFrames;

    [Tooltip("エフェクトのアニメーション速度")]
    [SerializeField] private float effectFramesPerSecond = 12f;

    [Tooltip("Playerを基準にしたエフェクトの生成位置")]
    [SerializeField]
    private Vector2 effectLocalOffset =
        new Vector2(0f, 1.2f);

    [Tooltip("エフェクトの大きさ")]
    [SerializeField] private float effectScale = 2f;

    [Tooltip("エフェクトの描画順")]
    [SerializeField] private int effectSortingOrder = 10;

    // ==============================
    // 内部変数
    // ==============================

    private bool isUnlocked = false;

    private float coolDownTimer = 0f;

    // ==============================
    // 初期設定
    // ==============================

    private void Start()
    {
        maxLevel = Mathf.Max(1, maxLevel);

        // Playerを自動取得
        if (player == null)
        {
            GameObject playerObject =
                GameObject.FindGameObjectWithTag("Player");

            if (playerObject != null)
            {
                player = playerObject.transform;
            }
        }

        // AimCursorを自動取得
        if (aimCursor == null)
        {
            GameObject cursorObject = GameObject.Find("AimCursor");

            if (cursorObject != null)
            {
                aimCursor = cursorObject.transform;
            }
        }

        // 現在のレベルに合わせて設定
        UpdateSkillStats();
    }

    // ==============================
    // 更新処理
    // ==============================

    private void Update()
    {
        if (!isUnlocked)
        {
            return;
        }

        if (player == null || aimCursor == null)
        {
            return;
        }

        // クールタイム中
        if (coolDownTimer > 0f)
        {
            coolDownTimer -= Time.deltaTime;
            return;
        }

        // 石化の魔眼を発動
        ActivateCybele();

        // クールタイム開始
        coolDownTimer = coolDownDuration;
    }

    // ==============================
    // レベルに応じた性能設定
    // ==============================

    private void UpdateSkillStats()
    {
        switch (currentLevel)
        {
            case 1:
                searchRadius = level1SearchRadius;
                petrifyDuration = level1PetrifyDuration;
                break;

            case 2:
                searchRadius = level2SearchRadius;
                petrifyDuration = level2PetrifyDuration;
                break;

            case 3:
                searchRadius = level3SearchRadius;
                petrifyDuration = level3PetrifyDuration;
                break;

            default:
                searchRadius = level1SearchRadius;
                petrifyDuration = level1PetrifyDuration;
                break;
        }

        Debug.Log(
            $"石化スキル性能更新 Lv.{currentLevel} " +
            $"範囲:{searchRadius} 石化時間:{petrifyDuration}秒"
        );
    }

    // ==============================
    // 石化スキル発動
    // ==============================

    private void ActivateCybele()
    {
        Vector2 playerPosition = player.position;

        // カーソル方向を取得
        Vector2 aimDirection =
            ((Vector2)aimCursor.position - playerPosition).normalized;

        if (aimDirection.sqrMagnitude <= 0.001f)
        {
            return;
        }

        // 魔眼エフェクトを再生
        PlayEffect();

        // シーン内の石化可能な敵を検索
        Petrifiable[] enemies = FindObjectsOfType<Petrifiable>();

        foreach (Petrifiable enemy in enemies)
        {
            if (enemy == null)
            {
                continue;
            }

            Vector2 enemyPosition = enemy.transform.position;

            // プレイヤーから敵への方向
            Vector2 toEnemy = enemyPosition - playerPosition;

            // 距離判定
            if (toEnemy.magnitude > searchRadius)
            {
                continue;
            }

            // 前方180度の角度判定
            float angle = Vector2.Angle(aimDirection, toEnemy);

            if (angle > 90f)
            {
                continue;
            }

            // 石化中の敵は無視
            if (enemy.IsPetrified())
            {
                continue;
            }

            // 敵を石化
            enemy.Petrify(petrifyDuration);
        }
    }

    // ==============================
    // 魔眼エフェクトを生成
    // ==============================

    private void PlayEffect()
    {
        if (effectFrames == null || effectFrames.Length == 0)
        {
            return;
        }

        if (player == null)
        {
            return;
        }

        // エフェクト用オブジェクトを作成
        GameObject effectObject = new GameObject("CybeleEffect");

        // Playerの子オブジェクトにする
        effectObject.transform.SetParent(player, false);

        // Playerを基準に生成位置を設定
        effectObject.transform.localPosition =
            new Vector3(
                effectLocalOffset.x,
                effectLocalOffset.y,
                0f
            );

        // エフェクトの大きさ
        effectObject.transform.localScale =
            Vector3.one * effectScale;

        // SpriteRendererを追加
        SpriteRenderer sr =
            effectObject.AddComponent<SpriteRenderer>();

        sr.sprite = effectFrames[0];
        sr.sortingOrder = effectSortingOrder;

        // アニメーション開始
        StartCoroutine(
            PlayEffectAnimation(effectObject, sr)
        );
    }

    // ==============================
    // スプライトシートのアニメーション
    // ==============================

    private IEnumerator PlayEffectAnimation(
        GameObject effectObject,
        SpriteRenderer sr)
    {
        float frameInterval =
            1f / Mathf.Max(1f, effectFramesPerSecond);

        for (int i = 0; i < effectFrames.Length; i++)
        {
            if (effectObject == null || sr == null)
            {
                yield break;
            }

            sr.sprite = effectFrames[i];

            yield return new WaitForSeconds(frameInterval);
        }

        // 再生終了後に削除
        if (effectObject != null)
        {
            Destroy(effectObject);
        }
    }

    // ==============================
    // スキル解放
    // ==============================

    public void SetSkillUnlocked(bool unlocked)
    {
        isUnlocked = unlocked;

        if (unlocked)
        {
            // 初回取得時はレベル1
            if (currentLevel == 0)
            {
                currentLevel = 1;
            }

            coolDownTimer = 0f;

            UpdateSkillStats();
        }
        else
        {
            currentLevel = 0;

            UpdateSkillStats();
        }

        Debug.Log(
            unlocked
                ? $"石化スキルを獲得！ Lv.{currentLevel}"
                : "石化スキルを未獲得状態にしました"
        );
    }

    // ==============================
    // レベルアップ
    // ==============================

    public bool LevelUp()
    {
        if (!isUnlocked)
        {
            return false;
        }

        if (currentLevel >= maxLevel)
        {
            return false;
        }

        currentLevel++;

        // レベルに応じた性能を更新
        UpdateSkillStats();

        Debug.Log(
            $"石化スキルがレベルアップ！ Lv.{currentLevel}"
        );

        return true;
    }

    // ==============================
    // 解放状態確認
    // ==============================

    public bool IsUnlocked()
    {
        return isUnlocked;
    }
}
