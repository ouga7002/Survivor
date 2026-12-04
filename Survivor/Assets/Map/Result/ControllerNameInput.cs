
using System;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using TMPro;

public class ControllerNameInput : MonoBehaviour
{
    [Header("選択中のキーの拡大演出")]
    [SerializeField] private float selectedScale = 1.2f;
    [SerializeField] private float normalScale = 1.0f;
    [SerializeField] private float scaleSpeed = 10f;

    [Header("名前表示")]
    [SerializeField] private TextMeshProUGUI nameDisplayText;

    [Header("文字ボタン A～Z（26個）")]
    [SerializeField] private Button[] characterButtons;

    [Header("操作ガイド画像")]
    [SerializeField] private Image inputGuideImage;
    [SerializeField] private Sprite inputGuideSprite;

    [SerializeField] private Image deleteGuideImage;
    [SerializeField] private Sprite deleteGuideSprite;

    [Header("削除ボタン（必要な場合のみ）")]
    [SerializeField] private Button deleteButton;

    [Header("名前決定ボタン")]
    [SerializeField] private Button confirmButton;
    [SerializeField] private Image confirmButtonImage;
    [SerializeField] private Sprite confirmButtonSprite;

    [Header("決定ボタンの拡大演出")]
    [SerializeField] private float confirmSelectedScale = 1.2f;
    [SerializeField] private float confirmNormalScale = 1.0f;

    [Header("名前設定")]
    [SerializeField] private int maxNameLength = 6;

    // 入力中の名前
    private string currentEnteredName = "";

    // 入力終了判定
    private bool isFinished = false;

    // 名前確定後の処理
    private Action<string> onCompleteCallback;

    // 文字ボタンの元の大きさ
    private Vector3[] originalScales;

    // 決定ボタンの元の大きさ
    private Vector3 confirmOriginalScale;


    // =====================================
    // 初期設定
    // =====================================

    private void Awake()
    {
        if (characterButtons == null)
            characterButtons = new Button[0];

        originalScales = new Vector3[characterButtons.Length];

        // A～Zのボタン設定
        for (int i = 0; i < characterButtons.Length; i++)
        {
            int index = i;

            if (characterButtons[i] == null)
                continue;

            // 元の大きさを保存
            originalScales[i] =
                characterButtons[i].transform.localScale;

            // 文字入力処理
            characterButtons[i].onClick.AddListener(
                () => AddCharacter((char)('A' + index))
            );
        }

        // 削除ボタン
        if (deleteButton != null)
        {
            deleteButton.onClick.AddListener(DeleteCharacter);
        }

        // 決定ボタン
        if (confirmButton != null)
        {
            confirmOriginalScale =
                confirmButton.transform.localScale;

            confirmButton.onClick.AddListener(FinishInput);
        }

        // A 選択画像
        if (inputGuideImage != null && inputGuideSprite != null)
        {
            inputGuideImage.sprite = inputGuideSprite;
            inputGuideImage.preserveAspect = true;
        }

        // B 1文字消す画像
        if (deleteGuideImage != null && deleteGuideSprite != null)
        {
            deleteGuideImage.sprite = deleteGuideSprite;
            deleteGuideImage.preserveAspect = true;
        }

        // 決定ボタン画像
        if (confirmButtonImage != null && confirmButtonSprite != null)
        {
            confirmButtonImage.sprite = confirmButtonSprite;
            confirmButtonImage.preserveAspect = true;
        }
    }


    // =====================================
    // 名前入力開始
    // =====================================

    public void StartNameInput(Action<string> onComplete)
    {
        onCompleteCallback = onComplete;

        currentEnteredName = "";
        isFinished = false;

        gameObject.SetActive(true);

        UpdateDisplay();

        // 最初はAを選択
        if (characterButtons.Length > 0 &&
            characterButtons[0] != null)
        {
            SetControllerFocus(characterButtons[0]);
        }
    }


    // =====================================
    // 文字追加
    // =====================================

    private void AddCharacter(char character)
    {
        if (isFinished) return;

        // 最大文字数チェック
        if (currentEnteredName.Length >= maxNameLength)
            return;

        currentEnteredName += character;

        UpdateDisplay();

        Debug.Log("現在の名前：" + currentEnteredName);
    }


    // =====================================
    // 1文字削除
    // =====================================

    public void DeleteCharacter()
    {
        if (isFinished) return;

        if (currentEnteredName.Length > 0)
        {
            currentEnteredName =
                currentEnteredName.Substring(
                    0,
                    currentEnteredName.Length - 1
                );

            UpdateDisplay();

            Debug.Log("1文字削除しました");
        }
    }


    // =====================================
    // 名前確定
    // =====================================

    public void FinishInput()
    {
        if (isFinished) return;

        // 空欄チェック
        if (string.IsNullOrEmpty(currentEnteredName))
        {
            Debug.Log("名前を入力してください。");
            return;
        }

        isFinished = true;

        Debug.Log("登録する名前：" + currentEnteredName);

        // ResultRankingUIへ名前を渡す
        onCompleteCallback?.Invoke(currentEnteredName);
    }


    // =====================================
    // 名前表示更新
    // =====================================

    private void UpdateDisplay()
    {
        if (nameDisplayText == null) return;

        string display = "";

        for (int i = 0; i < maxNameLength; i++)
        {
            if (i < currentEnteredName.Length)
            {
                display += currentEnteredName[i] + " ";
            }
            else if (i == currentEnteredName.Length)
            {
                display += "[_] ";
            }
            else
            {
                display += "_ ";
            }
        }

        nameDisplayText.text = display;
    }


    // =====================================
    // コントローラー選択位置変更
    // =====================================

    private void SetControllerFocus(Button targetButton)
    {
        if (targetButton == null) return;
        if (EventSystem.current == null) return;

        EventSystem.current.SetSelectedGameObject(null);

        EventSystem.current.SetSelectedGameObject(
            targetButton.gameObject
        );
    }


    // =====================================
    // 選択中のボタンを拡大
    // =====================================

    private void LateUpdate()
    {
        if (!gameObject.activeInHierarchy) return;
        if (EventSystem.current == null) return;

        if (originalScales == null) return;

        // 現在選択中のオブジェクト
        GameObject selected =
            EventSystem.current.currentSelectedGameObject;

        // A～Zの文字ボタン
        for (int i = 0; i < characterButtons.Length; i++)
        {
            Button button = characterButtons[i];

            if (button == null) continue;

            bool isSelected =
                selected == button.gameObject;

            float targetScale = isSelected
                ? selectedScale
                : normalScale;

            Vector3 targetSize =
                originalScales[i] * targetScale;

            button.transform.localScale =
                Vector3.Lerp(
                    button.transform.localScale,
                    targetSize,
                    Time.unscaledDeltaTime * scaleSpeed
                );
        }

        // 名前決定ボタン
        if (confirmButton != null)
        {
            bool isConfirmSelected =
                selected == confirmButton.gameObject;

            float targetScale = isConfirmSelected
                ? confirmSelectedScale
                : confirmNormalScale;

            Vector3 targetSize =
                confirmOriginalScale * targetScale;

            confirmButton.transform.localScale =
                Vector3.Lerp(
                    confirmButton.transform.localScale,
                    targetSize,
                    Time.unscaledDeltaTime * scaleSpeed
                );
        }
    }


    // =====================================
    // コントローラー操作
    // =====================================

    private void Update()
    {
        if (isFinished) return;
        if (!gameObject.activeInHierarchy) return;

        // Xbox Bボタン：1文字削除
        if (Input.GetKeyDown(KeyCode.JoystickButton1))
        {
            DeleteCharacter();
        }

        // PC Backspace：1文字削除
        if (Input.GetKeyDown(KeyCode.Backspace))
        {
            DeleteCharacter();
        }
    }


    // =====================================
    // パネルを閉じたときの処理
    // =====================================

    private void OnDisable()
    {
        if (originalScales == null) return;
        if (characterButtons == null) return;

        // 文字ボタンを元の大きさに戻す
        for (int i = 0; i < characterButtons.Length; i++)
        {
            if (characterButtons[i] == null) continue;

            characterButtons[i].transform.localScale =
                originalScales[i];
        }

        // 決定ボタンも元の大きさに戻す
        if (confirmButton != null)
        {
            confirmButton.transform.localScale =
                confirmOriginalScale;
        }
    }
}
