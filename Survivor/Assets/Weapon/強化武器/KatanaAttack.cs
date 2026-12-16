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

    private float attackTimer;
    private bool isAttacking;

    private SpriteRenderer katanaSpriteRenderer;
    private Collider2D katanaCollider;

    private PlayerStatus playerStatus;

    void Start()
    {
        // PlayerStatusを取得
        playerStatus = GetComponent<PlayerStatus>();

        if (aimCursor == null)
        {
            GameObject cObj = GameObject.Find("AimCursor");

            if (cObj != null)
                aimCursor = cObj.transform;
        }

        if (katanaVisualObject != null)
        {
            katanaSpriteRenderer =
                katanaVisualObject.GetComponent<SpriteRenderer>();

            katanaCollider =
                katanaVisualObject.GetComponent<Collider2D>();

            if (katanaSpriteRenderer != null)
                katanaSpriteRenderer.enabled = false;

            if (katanaCollider != null)
                katanaCollider.enabled = false;

            katanaVisualObject.SetActive(false);
        }
    }

    void Update()
    {
        if (aimCursor == null) return;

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

    IEnumerator SwingRoutine()
    {
        if (katanaVisualObject == null || aimCursor == null)
            yield break;

        isAttacking = true;

        katanaVisualObject.SetActive(true);

        if (katanaSpriteRenderer != null)
            katanaSpriteRenderer.enabled = true;

        if (katanaCollider != null)
            katanaCollider.enabled = true;

        float elapsed = 0f;

        while (elapsed < swingDuration)
        {
            if (aimCursor == null) break;

            elapsed += Time.deltaTime;

            float t = elapsed / swingDuration;

            Vector3 direction =
                (aimCursor.position - transform.position).normalized;

            float baseAngle =
                Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;

            float cursorDist =
                Vector3.Distance(transform.position, aimCursor.position);

            float katanaRadius =
                cursorDist + distanceAheadOfCursor;

            float startAngle =
                baseAngle - swingAngleRange / 2f;

            float endAngle =
                baseAngle + swingAngleRange / 2f;

            float smoothT = Mathf.SmoothStep(0f, 1f, t);

            float currentAngle =
                Mathf.Lerp(startAngle, endAngle, smoothT);

            float rad = currentAngle * Mathf.Deg2Rad;

            Vector3 offset = new Vector3(
                Mathf.Cos(rad),
                Mathf.Sin(rad),
                0f
            ) * katanaRadius;

            katanaVisualObject.transform.position =
                transform.position + offset;

            katanaVisualObject.transform.rotation =
                Quaternion.Euler(0f, 0f, currentAngle - 45f);

            yield return null;
        }

        if (katanaSpriteRenderer != null)
            katanaSpriteRenderer.enabled = false;

        if (katanaCollider != null)
            katanaCollider.enabled = false;

        katanaVisualObject.SetActive(false);

        isAttacking = false;
    }
}
