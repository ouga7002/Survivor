using UnityEngine;
using UnityEngine.UI;

public class MissionArrowIndicator : MonoBehaviour
{
    private GameObject arrowUIPrefab;
    private GameObject spawnedArrow;
    private RectTransform arrowRectTransform;
    private RectTransform canvasRectTransform;
    private Image arrowImage;

    private Transform targetTransform;
    private Camera mainCamera;
    private Canvas parentCanvas;

    [Header("画面端のマージン調整")]
    [SerializeField] private float edgeBuffer = 0.08f;

    [Header("追従の滑らかさ")]
    [SerializeField] private float followSpeed = 20f;

    [Header("矢印の向き補正（上が0度なら-90f、右向き画像なら0fなど調整）")]
    [SerializeField] private float angleOffset = -90f;

    // 外部からプレハブとターゲットを受け取って初期化する
    public void Init(GameObject prefab, Transform target)
    {
        arrowUIPrefab = prefab;
        targetTransform = target;

        mainCamera = Camera.main;
        parentCanvas = FindFirstObjectByType<Canvas>();

        if (arrowUIPrefab != null && parentCanvas != null)
        {
            canvasRectTransform = parentCanvas.GetComponent<RectTransform>();
            spawnedArrow = Instantiate(arrowUIPrefab, parentCanvas.transform);
            arrowRectTransform = spawnedArrow.GetComponent<RectTransform>();
            arrowImage = spawnedArrow.GetComponent<Image>();

            // 最前面に配置
            spawnedArrow.transform.SetAsLastSibling();
            spawnedArrow.SetActive(false);
        }
    }

    void LateUpdate()
    {
        if (targetTransform == null || spawnedArrow == null || mainCamera == null || canvasRectTransform == null)
        {
            if (spawnedArrow != null && spawnedArrow.activeSelf)
                spawnedArrow.SetActive(false);
            return;
        }

        // ターゲットのビューポート座標（画面内は X,Y: 0.0 ～ 1.0, Z > 0）
        Vector3 viewportPos = mainCamera.WorldToViewportPoint(targetTransform.position);

        bool isInScreen = viewportPos.x >= 0f && viewportPos.x <= 1f &&
                          viewportPos.y >= 0f && viewportPos.y <= 1f &&
                          viewportPos.z > 0f;

        if (isInScreen)
        {
            if (spawnedArrow.activeSelf)
                spawnedArrow.SetActive(false);
            return;
        }

        if (!spawnedArrow.activeSelf)
        {
            spawnedArrow.SetActive(true);
        }

        // 常に他のUIより前面に表示
        spawnedArrow.transform.SetAsLastSibling();

        // カメラの後ろにいる場合はビューポート座標を反転
        Vector2 vp2D = new Vector2(viewportPos.x, viewportPos.y);
        if (viewportPos.z < 0f)
        {
            vp2D = new Vector2(1f - vp2D.x, 1f - vp2D.y);
        }

        Vector2 center = new Vector2(0.5f, 0.5f);
        Vector2 dir = vp2D - center;
        if (dir.sqrMagnitude < 0.00001f)
        {
            dir = Vector2.up;
        }
        else
        {
            dir.Normalize();
        }

        float minX = edgeBuffer;
        float maxX = 1f - edgeBuffer;
        float minY = edgeBuffer;
        float maxY = 1f - edgeBuffer;

        // 画面中心からターゲット方向へのレイと、マージン枠の交点を求める
        float tX = dir.x > 0f ? (maxX - center.x) / dir.x : (dir.x < 0f ? (minX - center.x) / dir.x : float.MaxValue);
        float tY = dir.y > 0f ? (maxY - center.y) / dir.y : (dir.y < 0f ? (minY - center.y) / dir.y : float.MaxValue);
        float t = Mathf.Min(tX, tY);

        Vector2 clampedVP = center + dir * t;
        clampedVP.x = Mathf.Clamp(clampedVP.x, minX, maxX);
        clampedVP.y = Mathf.Clamp(clampedVP.y, minY, maxY);

        Vector2 screenPos = mainCamera.ViewportToScreenPoint(new Vector3(clampedVP.x, clampedVP.y, 0f));

        Camera canvasCam = parentCanvas.renderMode == RenderMode.ScreenSpaceCamera ? parentCanvas.worldCamera : null;
        RectTransformUtility.ScreenPointToLocalPointInRectangle(
            canvasRectTransform,
            screenPos,
            canvasCam,
            out Vector2 localPoint
        );

        arrowRectTransform.anchoredPosition = Vector2.Lerp(
            arrowRectTransform.anchoredPosition,
            localPoint,
            Time.deltaTime * followSpeed
        );

        // 画面上の方向ベクトルから角度を算出（ターゲット方向を指す）
        float angle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;
        arrowRectTransform.rotation = Quaternion.Euler(0f, 0f, angle + angleOffset);
    }

    void OnDestroy()
    {
        if (spawnedArrow != null)
        {
            Destroy(spawnedArrow);
        }
    }
}