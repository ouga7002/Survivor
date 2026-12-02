using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class RankingEntry
{
    public string playerName;
    public int score;
}

[System.Serializable]
public class RankingData
{
    public List<RankingEntry> entries = new List<RankingEntry>();
}

public static class RankingManager
{
    private const string SAVE_KEY = "GameTop10Ranking";
    private const int MAX_RANKING_COUNT = 10;

    /// <summary>
    /// 現在のTOP10ランキングを取得する
    /// </summary>
    public static List<RankingEntry> GetRanking()
    {
        if (!PlayerPrefs.HasKey(SAVE_KEY))
        {
            return new List<RankingEntry>();
        }

        string json = PlayerPrefs.GetString(SAVE_KEY);
        RankingData data = JsonUtility.FromJson<RankingData>(json);
        return data != null ? data.entries : new List<RankingEntry>();
    }

    /// <summary>
    /// スコアと名前をランキングに追加し、TOP10に絞って保存する
    /// </summary>
    public static void AddScore(string playerName, int score)
    {
        List<RankingEntry> entries = GetRanking();

        entries.Add(new RankingEntry
        {
            playerName = string.IsNullOrWhiteSpace(playerName) ? "PLAYER" : playerName,
            score = score
        });

        // スコアの降順（高い順）でソート
        entries.Sort((a, b) => b.score.CompareTo(a.score));

        // 11位以降を切り捨てる
        if (entries.Count > MAX_RANKING_COUNT)
        {
            entries.RemoveRange(MAX_RANKING_COUNT, entries.Count - MAX_RANKING_COUNT);
        }

        RankingData data = new RankingData { entries = entries };
        string json = JsonUtility.ToJson(data);
        PlayerPrefs.SetString(SAVE_KEY, json);
        PlayerPrefs.Save();
    }

    /// <summary>
    /// 今回のスコアがTOP10に入る（またはまだ10件埋まっていない）か判定する
    /// </summary>
    public static bool IsRankIn(int score)
    {
        List<RankingEntry> entries = GetRanking();
        if (entries.Count < MAX_RANKING_COUNT) return true;
        return score > entries[entries.Count - 1].score;
    }
}