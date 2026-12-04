
using UnityEngine;
using TMPro;

/// <summary>
/// ランキングの1行分を管理するクラス
/// 順位・名前・スコアを表示する
/// </summary>
public class RankingRowUI : MonoBehaviour
{
    [Header("表示するテキスト")]
    [SerializeField] private TextMeshProUGUI rankText;
    [SerializeField] private TextMeshProUGUI nameText;
    [SerializeField] private TextMeshProUGUI scoreText;

    /// <summary>
    /// ランキングデータを表示する
    /// </summary>
    public void SetData(int rank, string playerName, int score)
    {
        if (rankText != null)
            rankText.text = rank + "位";

        if (nameText != null)
            nameText.text = playerName;

        if (scoreText != null)
            scoreText.text = score.ToString("N0");
    }
}
