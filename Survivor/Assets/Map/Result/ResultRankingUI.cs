using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using TMPro;

public class ResultRankingUI : MonoBehaviour
{
    [Header("1. 初期画面（QUIT / RANKING）")]
    [SerializeField] private GameObject initialPanel;       // QUIT と RANKING をまとめる親パネル
    [SerializeField] private Button firstRankingButton;     // 最初にフォーカスを当てる RANKING ボタン

    [Header("2. 登録確認画面（Yes / No）")]
    [SerializeField] private GameObject confirmPanel;       // 「ランキングに残しますか？」パネル
    [SerializeField] private TextMeshProUGUI confirmMessageText; // 「ランキングに保存しますか？」を表示するテキスト
    [SerializeField] private Button yesButton;              // ConfirmPanel内の Yes ボタン
    [SerializeField] private Button noButton;               // ConfirmPanel内の No ボタン

    [Header("3. 名前入力画面")]
    [SerializeField] private GameObject nameInputPanel;     // 名前入力パネル
    [SerializeField] private ControllerNameInput nameInputController;

    [Header("4. TOP10ランキング表示画面")]
    [SerializeField] private GameObject rankingListPanel;   // ランキング一覧パネル
    [SerializeField] private Button rankingCloseButton;     // ランキング画面の QUIT（タイトルへ戻る）ボタン
    [SerializeField] private TextMeshProUGUI[] rankRowTexts;

    private int currentRunScore;

    /// <summary>
    /// リザルト開始時：まずは「QUIT / RANKING」の二択を出す
    /// </summary>
    public void OpenResult(int finalScore)
    {
        currentRunScore = finalScore;

        initialPanel.SetActive(true);
        confirmPanel.SetActive(false);
        nameInputPanel.SetActive(false);
        rankingListPanel.SetActive(false);

        SetControllerFocus(firstRankingButton);
    }

    // ① 初期画面の「RANKING」ボタンの OnClick に設定
    public void OnClickOpenRankingFlow()
    {
        initialPanel.SetActive(false);
        confirmPanel.SetActive(true);

        // 確認メッセージを表示
        if (confirmMessageText != null)
        {
            confirmMessageText.text = "ランキングに保存しますか？";
        }

        // 「Yes / No」の Yes にコントローラーのフォーカスを移動
        SetControllerFocus(yesButton);
    }

    // ② 確認画面の「Yes」ボタンの OnClick に設定
    public void OnClickRegisterYes()
    {
        confirmPanel.SetActive(false);
        nameInputPanel.SetActive(true);

        // 名前入力を開始し、確定したら保存してランキング一覧へ
        nameInputController.StartNameInput((enteredName) =>
        {
            RankingManager.AddScore(enteredName, currentRunScore);
            nameInputPanel.SetActive(false);
            ShowTop10Ranking();
        });
    }

    // ② 確認画面の「No」ボタンの OnClick に設定（登録せず見るだけ）
    public void OnClickRegisterNo()
    {
        confirmPanel.SetActive(false);
        ShowTop10Ranking();
    }

    /// <summary>
    /// ④ TOP10ランキングを描画して表示する
    /// </summary>
    private void ShowTop10Ranking()
    {
        rankingListPanel.SetActive(true);

        List<RankingEntry> entries = RankingManager.GetRanking();

        for (int i = 0; i < rankRowTexts.Length; i++)
        {
            if (i < entries.Count)
            {
                rankRowTexts[i].text = $"{i + 1,2}位   {entries[i].playerName,-6}   {entries[i].score:N0}";
            }
            else
            {
                rankRowTexts[i].text = $"{i + 1,2}位   ------   0";
            }
        }

        SetControllerFocus(rankingCloseButton);
    }

    private void SetControllerFocus(Button targetButton)
    {
        if (targetButton == null) return;
        EventSystem.current.SetSelectedGameObject(null);
        EventSystem.current.SetSelectedGameObject(targetButton.gameObject);
    }
}