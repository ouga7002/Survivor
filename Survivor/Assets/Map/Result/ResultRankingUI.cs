using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using TMPro;

/// <summary>
/// リザルト画面とランキング画面を管理するクラス
/// </summary>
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

    [Header("4. TOP10ランキング画面")]
    [SerializeField] private GameObject rankingListPanel;
    [SerializeField] private Button rankingCloseButton;

    [Header("トータルスコア表示")]
    [SerializeField] private GameObject totalScoreObject;

    [Header("ランキング表示")]
    [SerializeField] private RankingListUI rankingListUI;

    [Header("ランキング画面のAボタン入力クールタイム（秒）")]
    [SerializeField] private float inputCooldownAfterOpen = 0.15f;

    // 今回のゲームで獲得した最終スコア
    private int currentRunScore;

    // ランキング画面を開いた時刻（誤爆防止用）
    private float rankingOpenedTime = -10f;


    /// <summary>
    /// リザルト画面を開く
    /// ResultManagerから呼び出す
    /// </summary>
    public void OpenResult(int finalScore)
    {
        currentRunScore = finalScore;

        if (totalScoreObject != null)
        {
            totalScoreObject.SetActive(true);
        }

        initialPanel.SetActive(true);
        confirmPanel.SetActive(false);
        nameInputPanel.SetActive(false);
        rankingListPanel.SetActive(false);

        SetControllerFocus(firstRankingButton);
    }


    /// <summary>
    /// 初期画面のRANKINGボタン
    /// 10位以内なら保存確認画面へ、圏外なら直接ランキング表へ進む
    /// </summary>
    public void OnClickOpenRankingFlow()
    {
        initialPanel.SetActive(false);

        if (RankingManager.IsRankIn(currentRunScore))
        {
            confirmPanel.SetActive(true);

            if (confirmMessageText != null)
            {
                confirmMessageText.text = "ランキングに保存しますか？";
            }

            SetControllerFocus(yesButton);
        }
        else
        {
            // 10位以内に入らない場合は確認画面・名前入力をスキップしてランキング表へ
            ShowTop10Ranking();
        }
    }


    /// <summary>
    /// 確認画面のYesボタン
    /// 名前入力を開始する
    /// </summary>
    public void OnClickRegisterYes()
    {
        if (nameInputController == null)
        {
            Debug.LogError("ControllerNameInputが設定されていません。");
            return;
        }

        // 名前入力画面に移るタイミングでトータルスコアを非表示にする
        if (totalScoreObject != null)
        {
            totalScoreObject.SetActive(false);
        }

        confirmPanel.SetActive(false);
        nameInputPanel.SetActive(true);

        nameInputController.StartNameInput((enteredName) =>
        {
            // 名前と今回の最終スコアを保存
            RankingManager.AddScore(enteredName, currentRunScore);

            // 名前入力画面を閉じる
            nameInputPanel.SetActive(false);

            // ランキングを表示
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
        if (totalScoreObject != null)
        {
            totalScoreObject.SetActive(false);
        }

        initialPanel.SetActive(false);
        confirmPanel.SetActive(false);
        nameInputPanel.SetActive(false);

        rankingListPanel.SetActive(true);
        rankingOpenedTime = Time.unscaledTime;

        // ランキングデータを画面に反映
        if (rankingListUI != null)
        {
            rankingListUI.RefreshRanking();
        }
        else
        {
            Debug.LogError("RankingListUIが設定されていません。");
        }

        // QUITボタンにフォーカス
        SetControllerFocus(rankingCloseButton);
    }


    /// <summary>
    /// ランキング画面のQUITボタン
    /// </summary>
    public void OnClickRankingClose()
    {
        ResultManager resultManager =
            FindFirstObjectByType<ResultManager>();

        if (resultManager != null)
        {
            resultManager.GoToTitle();
        }
        else
        {
            Debug.LogError("ResultManagerが見つかりません。");
        }
    }


    /// <summary>
    /// ランキング画面表示中のコントローラー入力監視
    /// </summary>
    private void Update()
    {
        if (rankingListPanel == null || !rankingListPanel.activeInHierarchy)
            return;

        // 画面遷移直後のAボタン連打・持ち越しによる誤爆防止
        if (Time.unscaledTime - rankingOpenedTime < inputCooldownAfterOpen)
            return;

        // 選択が外れていたらQUITボタンにフォーカスを戻す
        if (EventSystem.current != null &&
            rankingCloseButton != null &&
            EventSystem.current.currentSelectedGameObject != rankingCloseButton.gameObject)
        {
            SetControllerFocus(rankingCloseButton);
        }

        // コントローラーのAボタン（JoystickButton0）でQUITボタンを押す
        if (Input.GetKeyDown(KeyCode.JoystickButton0))
        {
            if (rankingCloseButton != null && rankingCloseButton.interactable)
            {
                rankingCloseButton.onClick.Invoke();
            }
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
        EventSystem.current.SetSelectedGameObject(targetButton.gameObject);
    }
}