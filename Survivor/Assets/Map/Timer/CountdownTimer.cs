using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class CountdownTimer : MonoBehaviour
{
    public static CountdownTimer Instance { get; private set; } // ★他のスクリプトから呼び出しやすくする

    [Header("UI設定")]
    [SerializeField] private TextMeshProUGUI timerText;

    [Header("タイマー設定")]
    [SerializeField] private float totalTime = 300f;

    [Header("シーン設定")]
    [Tooltip("移行先のResultシーンの名前")]
    [SerializeField] private string resultSceneName = "ResultScene";

    private float currentTime;
    private bool isRunning = true;

    // ★ 外部から「現在の残り時間」を取得できるプロパティ
    public float RemainingTime => currentTime;

    // ★ 外部から「今タイマーが止まっているか（ボス戦中や終了時）」を判定できるプロパティ
    public bool IsTimeStopped => !isRunning || BossSpawner.IsBossActive;

    private void Awake()
    {
        // シングルトン化（どこからでも CountdownTimer.Instance でアクセスできるようにする）
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void Start()
    {
        currentTime = totalTime;
        UpdateTimerUI();
    }

    private void Update()
    {
        if (!isRunning) return;

        // ボス出現中はタイマーを停止
        if (BossSpawner.IsBossActive) return;

        // 時間を減らす
        if (currentTime > 0)
        {
            currentTime -= Time.deltaTime;

            if (currentTime <= 0)
            {
                currentTime = 0;
                TimerFinished();
            }
        }

        UpdateTimerUI();
    }

    private void UpdateTimerUI()
    {
        int minutes = Mathf.FloorToInt(currentTime / 60f);
        int seconds = Mathf.FloorToInt(currentTime % 60f);

        if (timerText != null)
        {
            timerText.text = string.Format("{0:00}:{1:00}", minutes, seconds);
        }
    }

    private void TimerFinished()
    {
        isRunning = false;
        Debug.Log("タイムアップ！リザルトシーンへ移動します。");
        SceneManager.LoadScene(resultSceneName);
    }
}