
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using TMPro;

public class ResultRankingUI : MonoBehaviour
{
    [Header("1. 初期画面（QUIT / RANKING）")]
    [SerializeField] private GameObject initialPanel;
    [SerializeField] private Button firstRankingButton;

    [Header("2. 登録確認画面（Yes / No）")]
    [SerializeField] private GameObject confirmPanel;
    [SerializeField] private TextMeshProUGUI confirmMessageText;
    [SerializeField] private Button yesButton;
    [SerializeField] private Button noButton;

    [Header("3. 名前入力画面")]
    [SerializeField] private GameObject nameInputPanel;
    [SerializeField] private ControllerNameInput nameInputController;

    [Header("4. TOP10ランキング表示画面")]
    [SerializeField] private GameObject rankingListPanel;
    [SerializeField] private Button rankingCloseButton;

    [Header("ランキング表示管理")]
    [SerializeField] private RankingListUI rankingListUI;

    // 今回のゲームで獲得した最終スコア
    private int currentRunScore;

    /// <summary>
    /// リザルト開始時に呼び出す
    /// </summary>
    public void OpenResult(int finalScore)
    {
        currentRunScore = finalScore;

        // 各画面を初期状態にする
        initialPanel.SetActive(true);
        confirmPanel.SetActive(false);
        nameInputPanel.SetActive(false);
        rankingListPanel.SetActive(false);

        // RANKINGボタンにフォーカス
        SetControllerFocus(firstRankingButton);
    }

    /// <summary>
    /// 初期画面のRANKINGボタン
    /// </summary>
    public void OnClickOpenRankingFlow()
    {
        initialPanel.SetActive(false);
        confirmPanel.SetActive(true);

        if (confirmMessageText != null)
        {
            confirmMessageText.text = "ランキングに保存しますか？";
        }

        // Yesボタンを選択状態にする
        SetControllerFocus(yesButton);
    }

    /// <summary>
    /// 確認画面のYesボタン
    /// 名前入力を開始する
    /// </summary>
    public void OnClickRegisterYes()
    {
        confirmPanel.SetActive(false);
        nameInputPanel.SetActive(true);

        // 名前入力を開始
        nameInputController.StartNameInput((enteredName) =>
        {
            // 名前と今回のスコアをランキングに保存
            RankingManager.AddScore(enteredName, currentRunScore);

            // 名前入力画面を閉じる
            nameInputPanel.SetActive(false);

            // ランキング画面を表示
            ShowTop10Ranking();
        });
    }

    /// <summary>
    /// 確認画面のNoボタン
    /// 登録せずにランキングを見る
    /// </summary>
    public void OnClickRegisterNo()
    {
        confirmPanel.SetActive(false);

        ShowTop10Ranking();
    }

    /// <summary>
    /// TOP10ランキングを表示する
    /// </summary>
    private void ShowTop10Ranking()
    {
        // 他の画面を閉じる
        initialPanel.SetActive(false);
        confirmPanel.SetActive(false);
        nameInputPanel.SetActive(false);

        // ランキング画面を開く
        rankingListPanel.SetActive(true);

        // ランキングのデータを取得して表示
        if (rankingListUI != null)
        {
            rankingListUI.ShowRanking();
        }
        else
        {
            Debug.LogError(
                "RankingListUIがInspectorに設定されていません。"
            );
        }

        // QUITボタンにフォーカス
        SetControllerFocus(rankingCloseButton);
    }

    /// <summary>
    /// ランキング画面のQUITボタン
    /// ButtonのOnClickに設定する
    /// </summary>
    public void OnClickRankingClose()
    {
        // タイトル画面へ戻る
        // タイトルへ戻る処理は既存のResultManagerに任せる
        ResultManager resultManager =
            FindFirstObjectByType<ResultManager>();

        if (resultManager != null)
        {
            resultManager.GoToTitle();
        }
    }

    /// <summary>
    /// コントローラーの選択位置を変更する
    /// </summary>
    private void SetControllerFocus(Button targetButton)
    {
        if (targetButton == null)
            return;

        if (EventSystem.current == null)
            return;

        EventSystem.current.SetSelectedGameObject(null);
        EventSystem.current.SetSelectedGameObject(
            targetButton.gameObject
        );
    }
}
