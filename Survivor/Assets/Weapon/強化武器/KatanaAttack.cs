
using UnityEngine;
using System.Collections;

public class KatanaAttack : MonoBehaviour
{
    [Header("参照設定")]
    [SerializeField] private Transform aimCursor;
    [SerializeField] private GameObject katanaVisualObject;

    [Header("攻撃パラメータ")]
    [SerializeField] private float attackInterval = 2f;
    [SerializeField] private float swingDuration = 0.3f;

    [Tooltip("カーソルよりどれくらい先で攻撃するか")]
    [SerializeField] private float distanceAheadOfCursor = 1f;

    [Tooltip("刀を振る角度幅")]
    [SerializeField] private float swingAngleRange = 120f;

    [Header("レベル設定")]
    [SerializeField] private int maxLevel = 2;

    private int currentLevel = 1;

    public int CurrentLevel => currentLevel;
    public int MaxLevel => maxLevel;

    private float attackTimer;
    private bool isAttacking;

    // 1本目
    private SpriteRenderer[] firstRenderers;
    private Collider2D[] firstColliders;

    // 2本目
    private GameObject secondKatanaObject;
    private SpriteRenderer[] secondRenderers;
    private Collider2D[] secondColliders;

    private PlayerStatus playerStatus;

    private void Start()
    {
        playerStatus = GetComponent<PlayerStatus>();

        // AimCursor取得
        if (aimCursor == null)
        {
            GameObject cursorObject = GameObject.Find("AimCursor");

            if (cursorObject != null)
                aimCursor = cursorObject.transform;
        }

        if (katanaVisualObject == null)
        {
            Debug.LogError("Katana Visual Objectが設定されていません！");
            return;
        }

        // 1本目のRenderer・Collider取得
        firstRenderers =
            katanaVisualObject.GetComponentsInChildren<SpriteRenderer>(true);

        firstColliders =
            katanaVisualObject.GetComponentsInChildren<Collider2D>(true);

        // 1本目を非表示
        SetKatanaVisible(
            katanaVisualObject,
            firstRenderers,
            firstColliders,
            false
        );

        // 2本目を生成
        CreateSecondKatana();

        Debug.Log("KatanaAttackの初期化完了。現在のレベル：" + currentLevel);
    }

    // 2本目の刀を生成
    private void CreateSecondKatana()
    {
        if (katanaVisualObject == null) return;

        if (secondKatanaObject != null) return;

        // 1本目を複製
        secondKatanaObject = Instantiate(
            katanaVisualObject,
            katanaVisualObject.transform.parent
        );

        secondKatanaObject.name = "SecondKatana";

        // 2本目のRenderer・Collider取得
        secondRenderers =
            secondKatanaObject.GetComponentsInChildren<SpriteRenderer>(true);

        secondColliders =
            secondKatanaObject.GetComponentsInChildren<Collider2D>(true);

        // 2本目を非表示
        SetKatanaVisible(
            secondKatanaObject,
            secondRenderers,
            secondColliders,
            false
        );

        Debug.Log("2本目の刀を生成しました！");
    }

    private void Update()
    {
        if (aimCursor == null) return;
        if (katanaVisualObject == null) return;

        if (!isAttacking)
        {
            attackTimer += Time.deltaTime;

            float currentInterval = attackInterval;

            if (playerStatus != null)
            {
                currentInterval /= Mathf.Max(
                    0.01f,
                    playerStatus.AttackSpeedMultiplier
                );
            }

            if (attackTimer >= currentInterval)
            {
                attackTimer = 0f;
                StartCoroutine(SwingRoutine());
            }
        }
    }

    // 強化レベル設定
    public void SetUpgradeLevel(int level)
    {
        currentLevel = Mathf.Clamp(level, 1, maxLevel);

        Debug.Log("刀の強化レベルを設定：Lv." + currentLevel);
    }

    // 刀の表示切り替え
    private void SetKatanaVisible(
        GameObject katanaObject,
        SpriteRenderer[] renderers,
        Collider2D[] colliders,
        bool visible)
    {
        if (katanaObject == null) return;

        katanaObject.SetActive(visible);

        if (renderers != null)
        {
            foreach (SpriteRenderer renderer in renderers)
            {
                if (renderer != null)
                    renderer.enabled = visible;
            }
        }

        if (colliders != null)
        {
            foreach (Collider2D collider in colliders)
            {
                if (collider != null)
                    collider.enabled = visible;
            }
        }
    }

    // 刀の攻撃処理
    private IEnumerator SwingRoutine()
    {
        if (katanaVisualObject == null || aimCursor == null)
            yield break;

        isAttacking = true;

        // 2本目がまだなければ生成
        if (currentLevel >= 2 && secondKatanaObject == null)
        {
            CreateSecondKatana();
        }

        // 1本目を表示
        SetKatanaVisible(
            katanaVisualObject,
            firstRenderers,
            firstColliders,
            true
        );

        // Lv.2なら2本目も表示
        bool useSecondKatana =
            currentLevel >= 2 && secondKatanaObject != null;

        if (useSecondKatana)
        {
            SetKatanaVisible(
                secondKatanaObject,
                secondRenderers,
                secondColliders,
                true
            );
        }

        float elapsed = 0f;

        while (elapsed < swingDuration)
        {
            if (aimCursor == null) break;

            elapsed += Time.deltaTime;

            float t = elapsed / swingDuration;

            float smoothT = Mathf.SmoothStep(0f, 1f, t);

            // カーソル方向
            Vector3 direction =
                (aimCursor.position - transform.position).normalized;

            float baseAngle =
                Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;

            float cursorDist =
                Vector3.Distance(
                    transform.position,
                    aimCursor.position
                );

            float katanaRadius =
                cursorDist + distanceAheadOfCursor;

            // 1本目：カーソル方向
            UpdateKatanaPosition(
                katanaVisualObject,
                baseAngle,
                katanaRadius,
                smoothT
            );

            // 2本目：180度反対方向
            if (useSecondKatana)
            {
                UpdateKatanaPosition(
                    secondKatanaObject,
                    baseAngle + 180f,
                    katanaRadius,
                    smoothT
                );
            }

            yield return null;
        }

        // 攻撃終了：1本目を非表示
        SetKatanaVisible(
            katanaVisualObject,
            firstRenderers,
            firstColliders,
            false
        );

        // 攻撃終了：2本目を非表示
        if (secondKatanaObject != null)
        {
            SetKatanaVisible(
                secondKatanaObject,
                secondRenderers,
                secondColliders,
                false
            );
        }

        isAttacking = false;
    }

    // 刀の位置・角度を更新
    private void UpdateKatanaPosition(
        GameObject katana,
        float baseAngle,
        float katanaRadius,
        float smoothT)
    {
        if (katana == null) return;

        float startAngle =
            baseAngle - swingAngleRange / 2f;

        float endAngle =
            baseAngle + swingAngleRange / 2f;

        float currentAngle =
            Mathf.Lerp(startAngle, endAngle, smoothT);

        float rad = currentAngle * Mathf.Deg2Rad;

        Vector3 offset = new Vector3(
            Mathf.Cos(rad),
            Mathf.Sin(rad),
            0f
        ) * katanaRadius;

        katana.transform.position =
            transform.position + offset;

        katana.transform.rotation =
            Quaternion.Euler(
                0f,
                0f,
                currentAngle - 45f
            );
    }
}
