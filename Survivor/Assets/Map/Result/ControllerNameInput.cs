using System;
using UnityEngine;
using TMPro;

public class ControllerNameInput : MonoBehaviour
{
    [Header("文字表示用のTextMeshPro（例：5文字分なら5個）")]
    [SerializeField] private TextMeshProUGUI[] charTexts;

    [Header("選択中の文字ハイライト色")]
    [SerializeField] private Color selectedColor = Color.yellow;
    [SerializeField] private Color normalColor = Color.white;

    // 選べる文字一覧（必要に応じて記号などを追加可能）
    private const string CHARS = "ABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789_ ";

    private int[] charIndices;
    private int currentCursor = 0;
    private float inputCooldown = 0f;
    private bool isInputActive = false;

    private Action<string> onConfirmCallback;

    /// <summary>
    /// 名前入力を開始する
    /// </summary>
    public void StartNameInput(Action<string> onConfirm)
    {
        onConfirmCallback = onConfirm;
        charIndices = new int[charTexts.Length];

        // 初期値を "AAA.." にする（最後だけ空白などにしたい場合は調整可）
        for (int i = 0; i < charIndices.Length; i++)
        {
            charIndices[i] = 0;
        }

        currentCursor = 0;
        isInputActive = true;
        inputCooldown = 0.2f; // 画面切り替え直後の誤爆防止
        UpdateDisplay();
    }

    private void Update()
    {
        if (!isInputActive) return;

        if (inputCooldown > 0f)
        {
            inputCooldown -= Time.unscaledDeltaTime; // ポーズ中でも動くようにunscaledを使用
            return;
        }

        // 旧InputManager基準（New Input Systemの場合は適宜読み替え可）
        float horizontal = Input.GetAxisRaw("Horizontal");
        float vertical = Input.GetAxisRaw("Vertical");

        // 左右でカーソル移動
        if (horizontal > 0.5f)
        {
            currentCursor = (currentCursor + 1) % charTexts.Length;
            inputCooldown = 0.18f;
            UpdateDisplay();
        }
        else if (horizontal < -0.5f)
        {
            currentCursor = (currentCursor - 1 + charTexts.Length) % charTexts.Length;
            inputCooldown = 0.18f;
            UpdateDisplay();
        }

        // 上下で文字変更
        if (vertical > 0.5f)
        {
            charIndices[currentCursor] = (charIndices[currentCursor] + 1) % CHARS.Length;
            inputCooldown = 0.12f;
            UpdateDisplay();
        }
        else if (vertical < -0.5f)
        {
            charIndices[currentCursor] = (charIndices[currentCursor] - 1 + CHARS.Length) % CHARS.Length;
            inputCooldown = 0.12f;
            UpdateDisplay();
        }

        // 決定ボタン（Submit = コントローラーのAボタン / Enter / Space）
        if (Input.GetButtonDown("Submit"))
        {
            ConfirmName();
        }
    }

    private void UpdateDisplay()
    {
        for (int i = 0; i < charTexts.Length; i++)
        {
            charTexts[i].text = CHARS[charIndices[i]].ToString();
            charTexts[i].color = (i == currentCursor) ? selectedColor : normalColor;
        }
    }

    private void ConfirmName()
    {
        isInputActive = false;

        char[] resultChars = new char[charTexts.Length];
        for (int i = 0; i < charTexts.Length; i++)
        {
            resultChars[i] = CHARS[charIndices[i]];
        }

        // 後ろの空白を削除して文字列化
        string finalName = new string(resultChars).Trim();
        if (string.IsNullOrEmpty(finalName)) finalName = "PLAYER";

        onConfirmCallback?.Invoke(finalName);
    }
}