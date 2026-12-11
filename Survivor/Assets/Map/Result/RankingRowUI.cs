using UnityEngine;
using TMPro;

public class RankingRowUI : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI rankText;
    [SerializeField] private TextMeshProUGUI nameText;
    [SerializeField] private TextMeshProUGUI scoreText;

    // 記録がある行の表示
    public void SetData(int rank, string playerName, int score)
    {
        if (rankText != null) rankText.text = $"{rank}位";
        if (nameText != null) nameText.text = playerName;
        if (scoreText != null) scoreText.text = score.ToString("N0");
    }

    // 記録がない行の表示（ランクだけ表示し、名前とスコアは空にする）
    public void SetEmpty(int rank)
    {
        if (rankText != null) rankText.text = $"{rank}位";
        if (nameText != null) nameText.text = "";
        if (scoreText != null) scoreText.text = "";
    }
}