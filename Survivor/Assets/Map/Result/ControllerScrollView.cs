using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// コントローラーのスティック入力で ScrollRect を上下スクロールさせる
/// </summary>
public class ControllerScrollView : MonoBehaviour
{
    [SerializeField] private ScrollRect scrollRect;
    [SerializeField] private GameObject activeTargetPanel; // RankingListPanel など表示中のみ動かす対象
    [SerializeField] private float scrollSpeed = 1.5f;
    [SerializeField] private float deadzone = 0.15f;

    private void Update()
    {
        if (scrollRect == null) return;

        // ランキング画面が表示されていないときは動かさない
        if (activeTargetPanel != null && !activeTargetPanel.activeInHierarchy) return;

        // 従来の Input Manager（左スティック上下 / 垂直軸）を取得
        float verticalInput = Input.GetAxis("Vertical");

        if (Mathf.Abs(verticalInput) < deadzone) return;

        // verticalNormalizedPosition は 1.0（上）〜 0.0（下）
        float nextPos = scrollRect.verticalNormalizedPosition + verticalInput * scrollSpeed * Time.unscaledDeltaTime;
        scrollRect.verticalNormalizedPosition = Mathf.Clamp01(nextPos);
    }
}