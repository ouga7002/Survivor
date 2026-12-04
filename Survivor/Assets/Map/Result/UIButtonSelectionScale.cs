
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

/// <summary>
/// 選択中のUIボタンを拡大するクラス
/// RANKING・QUITなどに使用する
/// </summary>
public class UIButtonSelectionScale : MonoBehaviour
{
    [Header("拡大させるボタン")]
    [SerializeField] private Button[] targetButtons;

    [Header("拡大設定")]
    [SerializeField] private float selectedScale = 1.2f;
    [SerializeField] private float normalScale = 1.0f;
    [SerializeField] private float scaleSpeed = 10f;

    // 各ボタンの元の大きさ
    private Vector3[] originalScales;

    private void Awake()
    {
        // 元の大きさを保存
        originalScales = new Vector3[targetButtons.Length];

        for (int i = 0; i < targetButtons.Length; i++)
        {
            if (targetButtons[i] == null)
                continue;

            originalScales[i] =
                targetButtons[i].transform.localScale;
        }
    }

    private void LateUpdate()
    {
        if (EventSystem.current == null)
            return;

        // 現在選択されているオブジェクト
        GameObject selectedObject =
            EventSystem.current.currentSelectedGameObject;

        for (int i = 0; i < targetButtons.Length; i++)
        {
            Button button = targetButtons[i];

            if (button == null)
                continue;

            // 選択中かどうか
            bool isSelected =
                selectedObject == button.gameObject;

            // 拡大率を決める
            float scale = isSelected
                ? selectedScale
                : normalScale;

            Vector3 targetSize =
                originalScales[i] * scale;

            // 滑らかに拡大・縮小
            button.transform.localScale =
                Vector3.Lerp(
                    button.transform.localScale,
                    targetSize,
                    Time.unscaledDeltaTime * scaleSpeed
                );
        }
    }

    private void OnDisable()
    {
        if (targetButtons == null || originalScales == null)
            return;

        // 元の大きさに戻す
        for (int i = 0; i < targetButtons.Length; i++)
        {
            if (targetButtons[i] == null)
                continue;

            targetButtons[i].transform.localScale =
                originalScales[i];
        }
    }
}
