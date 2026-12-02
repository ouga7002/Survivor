using UnityEngine;
using UnityEngine.SceneManagement; // シーン切り替えに必要
using TMPro; // スコア表示のTextMeshPro用（もし使っている場合）

public class ResultManager : MonoBehaviour
{
    [Header("スコア表示用")]
    [SerializeField] private TextMeshProUGUI scoreText; // 画面上の「Score : 0」などのテキスト

    private int finalScore = 0;

    private void Start()
    {
        // 1. 前のシーン（ゲーム画面）からスコアを受け取る（例としてPlayerPrefsから取得する一般的な例）
        // ※ もし別の方法（Static変数など）でスコアを渡している場合はここを書き換えてください
        finalScore = PlayerPrefs.GetInt("LastScore", 1250); // デスト用初期値1250

        // 画面のスコアテキストを更新
        if (scoreText != null)
        {
            scoreText.text = "Score : " + finalScore.ToString("N0");
        }

        // 2. リザルト画面が開いたら、ランキングシステム（Yes/No選択）を起動する
        ResultRankingUI rankingUI = GetComponent<ResultRankingUI>();
        if (rankingUI != null)
        {
            rankingUI.OpenResult(finalScore);
        }
    }

    // タイトル画面へ戻るための関数（「タイトルへ戻る」ボタン等の OnClick に設定）
    public void GoToTitle()
    {
        // "TitleScene" の部分は、実際のタイトル画面のシーン名に書き換えてください
        SceneManager.LoadScene("TitleScene");
    }
}