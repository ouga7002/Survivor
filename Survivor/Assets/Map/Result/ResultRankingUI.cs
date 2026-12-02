using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using TMPro;

public class ResultRankingUI : MonoBehaviour
{
    [Header("パネル切り替え用オブジェクト")]
    [SerializeField] private GameObject confirmPanel;     // 「ランキングに登録しますか？ [はい / いいえ]」のパネル
    [SerializeField] private GameObject nameInputPanel;   // 名前入力パネル
    [SerializeField] private GameObject rankingListPanel; // TOP10ランキング表示パネル

    [Header("最初にコントローラーで選択させるボタン")]
    [SerializeField] private Button yesButton;            // 「登録する」ボタン
    [SerializeField] private Button retryOrTitleButton;   // ランキング表示後の「タイトルへ戻る」等のボタン

    [Header("コンポーネント参照")]
    [SerializeField] private ControllerNameInput nameInputController;

    [Header("TOP10表示用TextMeshPro（1位〜10位の10個を順番にセット）")]
    [SerializeField] private TextMeshProUGUI[] rankRowTexts;

    private int currentRunScore;

    /// <summary>
    /// リザルト画面が開いたときに外部（ScoreManager等）からこのメソッドを呼ぶ
    /// </summary>
    public void OpenResult(int finalScore)
    {
        currentRunScore = finalScore;

        confirmPanel.SetActive(true);
        nameInputPanel.SetActive(false);
        rankingListPanel.SetActive(false);

        // ★ コントローラーで即座にボタンを選べるようにフォーカスを当てる
        EventSystem.current.SetSelectedGameObject(null);
        EventSystem.current.SetSelectedGameObject(yesButton.gameObject);
    }

    // 「はい（登録する）」ボタンの OnClick に設定
    public void OnClickRegisterYes()
    {
        confirmPanel.SetActive(false);
        nameInputPanel.SetActive(true);

        // 名前入力を開始し、確定したらスコアを保存してランキング表示へ移る
        nameInputController.StartNameInput((enteredName) =>
        {
            RankingManager.AddScore(enteredName, currentRunScore);
            nameInputPanel.SetActive(false);
            ShowTop10Ranking();
        });
    }

    // 「いいえ（登録しない）」ボタンの OnClick に設定
    public void OnClickRegisterNo()
    {
        confirmPanel.SetActive(false);
        ShowTop10Ranking();
    }

    /// <summary>
    /// TOP10ランキングを画面に描画する
    /// </summary>
    private void ShowTop10Ranking()
    {
        rankingListPanel.SetActive(true);

        List<RankingEntry> entries = RankingManager.GetRanking();

        for (int i = 0; i < rankRowTexts.Length; i++)
        {
            if (i < entries.Count)
            {
                // 例: "1位   PLAYER   12500"
                rankRowTexts[i].text = $"{i + 1,2}位   {entries[i].playerName,-6}   {entries[i].score:N0}";
            }
            else
            {
                // まだ記録がない順位
                rankRowTexts[i].text = $"{i + 1,2}位   ------   0";
            }
        }

        // ランキング表示後、コントローラーで「タイトルへ戻る」等を押せるようにフォーカスを移す
        if (retryOrTitleButton != null)
        {
            EventSystem.current.SetSelectedGameObject(null);
            EventSystem.current.SetSelectedGameObject(retryOrTitleButton.gameObject);
        }
    }
}