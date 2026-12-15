
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem;

public class PlayerStatus : MonoBehaviour
{
    [Header("初期ステータス")]
    [Tooltip("攻撃力（初期値: 100）")]
    [SerializeField] private float baseAtk = 100f;

    [Tooltip("最大体力（初期値: 100）")]
    [SerializeField] private float baseHp = 100f;

    [Tooltip("移動速度（初期値: 5）")]
    [SerializeField] private float baseSpeed = 5f;

    [Header("ガチャポイント")]
    public int CurrentGP { get; private set; } = 0;

    [Header("スコア")]
    public int CurrentScore { get; private set; } = 0;

    // 現在のステータス
    public float CurrentAtk { get; private set; }
    public float MaxHp { get; private set; }
    public float CurrentHp { get; private set; }
    public float MoveSpeed { get; private set; }

    // スコア倍率
    private float scoreMultiplier = 1f;

    // 攻撃力強化
    private float attackUpMultiplier = 1f;
    private float attackUpEndTime = 0f;

    // =====================================
    // コントローラー振動設定
    // =====================================

    [Header("コントローラー振動設定")]

    [Tooltip("振動の強さ（左モーター）")]
    [Range(0f, 1f)]
    [SerializeField] private float lowFrequencyMotor = 0.5f;

    [Tooltip("振動の強さ（右モーター）")]
    [Range(0f, 1f)]
    [SerializeField] private float highFrequencyMotor = 0.8f;

    [Tooltip("振動する時間")]
    [SerializeField] private float vibrationDuration = 0.2f;

    private Coroutine vibrationCoroutine;

    // =====================================
    // 初期設定
    // =====================================

    void Awake()
    {
        ScoreData.TotalScore = 0;

        CurrentAtk = baseAtk;
        MaxHp = baseHp;
        CurrentHp = baseHp;
        MoveSpeed = baseSpeed;
    }

    void Update()
    {
        // 攻撃力強化の終了
        if (attackUpMultiplier > 1f &&
            Time.time >= attackUpEndTime)
        {
            attackUpMultiplier = 1f;
            CurrentAtk = baseAtk;

            Debug.Log("攻撃力アップ終了");
        }
    }

    // =====================================
    // 移動速度の変更
    // =====================================

    public void SetMoveSpeed(float speed)
    {
        if (speed <= 0) return;

        MoveSpeed = speed;

        Debug.Log($"移動速度を変更しました：{MoveSpeed}");
    }

    // =====================================
    // 移動速度を初期値に戻す
    // =====================================

    public void ResetMoveSpeed()
    {
        MoveSpeed = baseSpeed;

        Debug.Log($"移動速度を初期値に戻しました：{MoveSpeed}");
    }

    // =====================================
    // GPを獲得
    // =====================================

    public void AddGatyaPoint(int amount)
    {
        if (amount <= 0) return;

        CurrentGP += amount;

        Debug.Log(
            $"ガチャポイントを{amount}獲得！ 現在のガチャポイント：{CurrentGP}"
        );
    }

    // =====================================
    // GPを消費
    // =====================================

    public bool TrySpendGatyaPoint(int amount)
    {
        if (amount <= 0) return false;

        if (CurrentGP < amount)
        {
            Debug.Log("ガチャポイントが足りません！");
            return false;
        }

        CurrentGP -= amount;

        Debug.Log(
            $"ガチャポイントを{amount}消費！ 残りGP：{CurrentGP}"
        );

        return true;
    }

    // =====================================
    // HPを回復
    // =====================================

    public void Heal(float amount)
    {
        if (amount <= 0 || CurrentHp <= 0) return;

        CurrentHp += amount;

        if (CurrentHp > MaxHp)
        {
            CurrentHp = MaxHp;
        }

        Debug.Log(
            $"HPが{amount}回復！ 現在のHP：{CurrentHp}/{MaxHp}"
        );
    }

    // =====================================
    // 攻撃力を一定時間上昇
    // =====================================

    public void ApplyAttackUp(float percent, float duration)
    {
        if (percent <= 0 || duration <= 0) return;

        attackUpMultiplier = 1f + percent / 100f;

        CurrentAtk = baseAtk * attackUpMultiplier;

        attackUpEndTime = Time.time + duration;

        Debug.Log(
            $"攻撃力が{percent}%アップ！ 現在の攻撃力：{CurrentAtk}"
        );
    }

    // =====================================
    // スコアを獲得
    // =====================================

    public void AddScore(int amount)
    {
        if (amount <= 0) return;

        // スコア倍率を適用
        int finalScore = Mathf.RoundToInt(amount * scoreMultiplier);

        CurrentScore += finalScore;
        ScoreData.TotalScore += finalScore;

        Debug.Log($"スコアを{finalScore}獲得！ 現在のスコア：{CurrentScore}");
    }

    // =====================================
    // スコア倍率の変更
    // =====================================

    public void SetScoreMultiplier(float multiplier)
    {
        if (multiplier < 1f) return;

        scoreMultiplier = multiplier;

        Debug.Log($"スコア倍率を変更しました：{scoreMultiplier}倍");
    }

    // =====================================
    // スコア倍率を初期値に戻す
    // =====================================

    public void ResetScoreMultiplier()
    {
        scoreMultiplier = 1f;

        Debug.Log("スコア倍率を初期値に戻しました");
    }

    // =====================================
    // ダメージを受ける
    // =====================================

    public void TakeDamage(float damage)
    {
        if (damage <= 0 || CurrentHp <= 0) return;

        CurrentHp -= damage;

        if (CurrentHp < 0)
        {
            CurrentHp = 0;
        }

        Debug.Log("プレイヤーHP：" + CurrentHp);

        // ダメージを受けたらコントローラーを振動
        StartControllerVibration();

        if (CurrentHp <= 0)
        {
            Die();
        }
    }

    // =====================================
    // コントローラー振動開始
    // =====================================

    void StartControllerVibration()
    {
        // コントローラーが接続されていない場合
        if (Gamepad.current == null)
        {
            return;
        }

        // 前回の振動を停止
        if (vibrationCoroutine != null)
        {
            StopCoroutine(vibrationCoroutine);
            vibrationCoroutine = null;
        }

        // 振動開始
        vibrationCoroutine = StartCoroutine(
            ControllerVibrationRoutine(Gamepad.current)
        );
    }

    // =====================================
    // コントローラー振動処理
    // =====================================

    IEnumerator ControllerVibrationRoutine(Gamepad gamepad)
    {
        if (gamepad == null) yield break;

        gamepad.SetMotorSpeeds(
            lowFrequencyMotor,
            highFrequencyMotor
        );

        // 指定時間振動
        yield return new WaitForSecondsRealtime(
            vibrationDuration
        );

        // 振動停止
        if (gamepad != null)
        {
            gamepad.ResetHaptics();
        }

        vibrationCoroutine = null;
    }

    // =====================================
    // コントローラー振動停止
    // =====================================

    void StopControllerVibration()
    {
        if (vibrationCoroutine != null)
        {
            StopCoroutine(vibrationCoroutine);
            vibrationCoroutine = null;
        }

        if (Gamepad.current != null)
        {
            Gamepad.current.ResetHaptics();
        }
    }

    void OnDisable()
    {
        StopControllerVibration();
    }

    // =====================================
    // デバッグ確認用
    // =====================================

    [ContextMenu("Debug Print Status")]
    public void PrintStatus()
    {
        Debug.Log(
            $"[PlayerStatus] HP: {CurrentHp}/{MaxHp} | ATK: {CurrentAtk} | SPEED: {MoveSpeed} | GP: {CurrentGP} | SCORE: {CurrentScore}"
        );
    }

    // =====================================
    // 死亡処理
    // =====================================

    void Die()
    {
        Debug.Log("プレイヤーが死亡しました");

        SceneManager.LoadScene("ResultScene");
    }
}
