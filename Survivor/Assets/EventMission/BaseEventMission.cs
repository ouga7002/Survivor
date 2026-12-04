using UnityEngine;

public abstract class BaseEventMission : MonoBehaviour
{
    [Header("ミッション基本設定")]
    [SerializeField] protected string missionTitle = "緊急ミッション";
    [TextArea]
    [SerializeField] protected string missionDescription = "ミッション内容";
    [SerializeField] protected float timeLimit = 30f;

    [Header("クリア報酬")]
    [SerializeField] protected int rewardGP = 50;
    [SerializeField] protected int rewardScore = 1000;

    protected Transform playerTransform;
    protected PlayerStatus playerStatus;
    protected EventMissionManager manager;

    public bool IsActive { get; protected set; }
    public float RemainingTime { get; protected set; }
    public string MissionTitle => missionTitle;
    public string MissionDescription => missionDescription;

    public void Initialize(EventMissionManager missionManager, Transform player, PlayerStatus status)
    {
        manager = missionManager;
        playerTransform = player;
        playerStatus = status;
    }

    public virtual void StartMission()
    {
        IsActive = true;
        RemainingTime = timeLimit;
        OnMissionStart();
    }

    public virtual void UpdateMission(float deltaTime)
    {
        if (!IsActive) return;

        RemainingTime -= deltaTime;

        // 引数なしで呼び出す
        OnMissionUpdate();

        if (IsActive && RemainingTime <= 0f)
        {
            FailMission();
        }
    }

    protected void CompleteMission()
    {
        if (!IsActive) return;
        IsActive = false;

        if (playerStatus != null)
        {
            playerStatus.AddGatyaPoint(rewardGP);
            playerStatus.AddScore(rewardScore);
        }

        OnMissionEnd();
        manager.NotifyMissionResult(true, $"【ミッションクリア！】GP +{rewardGP} 獲得！");
    }

    protected void FailMission()
    {
        if (!IsActive) return;
        IsActive = false;

        OnMissionEnd();
        manager.NotifyMissionResult(false, "【ミッション失敗...】時間切れ！");
    }

    protected abstract void OnMissionStart();
    protected abstract void OnMissionUpdate(); // 引数なし
    protected abstract void OnMissionEnd();
}