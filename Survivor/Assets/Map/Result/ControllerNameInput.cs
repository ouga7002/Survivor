using System;
using UnityEngine;
using TMPro;

public class ControllerNameInput : MonoBehaviour
{
    [Header("名前表示用のふつうのText")]
    [SerializeField] private TextMeshProUGUI nameDisplayText;

    [Header("最大文字数（例：6文字）")]
    [SerializeField] private int maxNameLength = 6;

    private string currentEnteredName = "";
    private bool isFinished = false;
    private Action<string> onCompleteCallback;

    public void StartNameInput(Action<string> onComplete)
    {
        Input.imeCompositionMode = IMECompositionMode.On;
        onCompleteCallback = onComplete;
        currentEnteredName = "";
        isFinished = false;
        gameObject.SetActive(true);
        UpdateDisplay();
    }

    private void Update()
    {
        if (isFinished) return;

        // PCのキーボードから入力された文字（日本語の確定文字やアルファベット）を取得
        foreach (char c in Input.inputString)
        {
            // バックスペース（1文字消去）
            if (c == '\b' && currentEnteredName.Length > 0)
            {
                currentEnteredName = currentEnteredName.Substring(0, currentEnteredName.Length - 1);
                UpdateDisplay();
            }
            // Enterキーや改行（決定）
            else if (c == '\n' || c == '\r')
            {
                if (currentEnteredName.Length > 0)
                {
                    FinishInput();
                    return;
                }
            }
            // 通常の文字（ひらがな、漢字、アルファベットなど）かつ最大文字数未満の場合
            else if (!char.IsControl(c) && currentEnteredName.Length < maxNameLength)
            {
                currentEnteredName += c;
                UpdateDisplay();
            }
        }

        // Backspaceキーの保険
        if (Input.GetKeyDown(KeyCode.Backspace) && currentEnteredName.Length > 0)
        {
            currentEnteredName = currentEnteredName.Substring(0, currentEnteredName.Length - 1);
            UpdateDisplay();
        }

        // Enterキーでの確定の保険
        if ((Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.KeypadEnter)) && currentEnteredName.Length > 0)
        {
            FinishInput();
        }
    }

    private void FinishInput()
    {
        if (isFinished) return;
        isFinished = true;
        onCompleteCallback?.Invoke(currentEnteredName);
    }

    private void UpdateDisplay()
    {
        if (nameDisplayText == null) return;

        // 入力中の文字を表示しつつ、次の入力位置にハイライト（[_]）を表示する
        string display = "";
        for (int i = 0; i < maxNameLength; i++)
        {
            if (i < currentEnteredName.Length)
            {
                display += currentEnteredName[i] + " ";
            }
            else if (i == currentEnteredName.Length)
            {
                display += "[_] "; // 現在の入力位置のハイライト
            }
            else
            {
                display += "_ ";
            }
        }
        nameDisplayText.text = display;
    }
}