
using UnityEngine;
using TMPro;

public class RankingRowUI : MonoBehaviour
{
    [Header("ランキング表示")]
    [SerializeField] private TextMeshProUGUI rankText;
    [SerializeField] private TextMeshProUGUI nameText;
    [SerializeField] private TextMeshProUGUI scoreText;

    // 行の表示位置とサイズを設定
    public void SetRowPosition(float yPosition)
    {
        RectTransform rect = GetComponent<RectTransform>();

        rect.anchorMin = new Vector2(0, 1);
        rect.anchorMax = new Vector2(1, 1);
        rect.pivot = new Vector2(0.5f, 1);

        rect.anchoredPosition = new Vector2(0, yPosition);
        rect.sizeDelta = new Vector2(0, 45);
    }

    // 順位・名前・スコアを表示
    public void SetData(int rank, string playerName, int score)
    {
        rankText.text = rank + "位";
        nameText.text = playerName;
        scoreText.text = score.ToString("N0");

        // 文字の配置
        rankText.alignment = TextAlignmentOptions.Center;
        nameText.alignment = TextAlignmentOptions.Left;
        scoreText.alignment = TextAlignmentOptions.Right;

        // 折り返しを無効化
        rankText.textWrappingMode = TextWrappingModes.NoWrap;
        nameText.textWrappingMode = TextWrappingModes.NoWrap;
        scoreText.textWrappingMode = TextWrappingModes.NoWrap;

        // それぞれの表示領域を設定
        SetTextRect(rankText.rectTransform, 0.00f, 0.15f);
        SetTextRect(nameText.rectTransform, 0.18f, 0.65f);
        SetTextRect(scoreText.rectTransform, 0.68f, 1.00f);
    }

    private void SetTextRect(RectTransform rect, float minX, float maxX)
    {
        rect.anchorMin = new Vector2(minX, 0);
        rect.anchorMax = new Vector2(maxX, 1);
        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;
    }
}
