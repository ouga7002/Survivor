
using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class ResultManager : MonoBehaviour
{
    [Header("スコア表示用")]
    [SerializeField] private TextMeshProUGUI scoreText;

    // 最終トータルスコア
    private int finalScore = 0;

    private void Start()
    {
        // ScoreDataから最終トータルスコアを取得
        finalScore = ScoreData.TotalScore;

        // スコアを画面に表示
        if (scoreText != null)
        {
            scoreText.text = "Score : " + finalScore.ToString("N0");
        }

        // ランキングシステムを起動
        ResultRankingUI rankingUI =
            GetComponent<ResultRankingUI>();

        if (rankingUI != null)
        {
            // 最終トータルスコアをランキングに渡す
            rankingUI.OpenResult(finalScore);
        }
    }

    // タイトル画面へ戻る
    public void GoToTitle()
    {
        SceneManager.LoadScene("TitleScene");
    }
}
