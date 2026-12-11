using System.Collections.Generic;
using UnityEngine;

// ランキング1件分のデータ
[System.Serializable]
public class RankingEntry
{
    public string playerName;
    public int score;
}

// ランキング全体の保存データ
[System.Serializable]
public class RankingData
{
    public List<RankingEntry> entries = new List<RankingEntry>();
}

public static class RankingManager
{
    // 保存に使用するキー
    private const string SAVE_KEY = "GameTop10Ranking";

    // 保存する最大人数
    private const int MAX_RANKING_COUNT = 10;

    /// <summary>
    /// 保存されているランキングを取得する
    /// </summary>
    public static List<RankingEntry> GetRanking()
    {
        // 保存データがない場合は空のリストを返す
        if (!PlayerPrefs.HasKey(SAVE_KEY))
        {
            return new List<RankingEntry>();
        }

        // JSONデータを読み込む
        string json = PlayerPrefs.GetString(SAVE_KEY);

        if (string.IsNullOrEmpty(json))
        {
            return new List<RankingEntry>();
        }

        // JSONをランキングデータに変換
        RankingData data = JsonUtility.FromJson<RankingData>(json);

        if (data == null || data.entries == null)
        {
            return new List<RankingEntry>();
        }

        // 不正なデータを除外
        data.entries.RemoveAll(entry => entry == null);

        // スコアの高い順に並べる
        data.entries.Sort((a, b) => b.score.CompareTo(a.score));

        // 万が一10人を超えていたらトリムする
        if (data.entries.Count > MAX_RANKING_COUNT)
        {
            data.entries.RemoveRange(
                MAX_RANKING_COUNT,
                data.entries.Count - MAX_RANKING_COUNT
            );
        }

        return data.entries;
    }

    /// <summary>
    /// 名前とスコアをランキングに追加する
    /// </summary>
    public static void AddScore(string playerName, int score)
    {
        // 名前が空ならPLAYERにする
        if (string.IsNullOrWhiteSpace(playerName))
        {
            playerName = "PLAYER";
        }

        // 現在のランキングを取得
        List<RankingEntry> entries = GetRanking();

        // 新しいランキングデータを作成
        RankingEntry newEntry = new RankingEntry
        {
            playerName = playerName,
            score = score
        };

        entries.Add(newEntry);

        // スコアの高い順に並べ替える
        entries.Sort((a, b) => b.score.CompareTo(a.score));

        // TOP10を超える場合は、11番目以降（下位の余分なデータ）を切り捨てる
        if (entries.Count > MAX_RANKING_COUNT)
        {
            entries.RemoveRange(
                MAX_RANKING_COUNT,
                entries.Count - MAX_RANKING_COUNT
            );
        }

        // JSON形式に変換
        RankingData data = new RankingData
        {
            entries = entries
        };

        string json = JsonUtility.ToJson(data);

        // 保存
        PlayerPrefs.SetString(SAVE_KEY, json);
        PlayerPrefs.Save();

        Debug.Log("ランキング保存完了：" + playerName + " / " + score);
    }

    /// <summary>
    /// 今回のスコアがTOP10に入るか判定する
    /// </summary>
    public static bool IsRankIn(int score)
    {
        List<RankingEntry> entries = GetRanking();

        // 10人未満なら余裕でランクイン
        if (entries.Count < MAX_RANKING_COUNT)
        {
            return true;
        }

        // すでに10人いる場合、最下位（10位＝インデックス9）のスコアより高ければランクイン
        return score > entries[entries.Count - 1].score;
    }

    /// <summary>
    /// ランキングデータをすべて削除する（テスト用）
    /// </summary>
    public static void ClearRanking()
    {
        PlayerPrefs.DeleteKey(SAVE_KEY);
        PlayerPrefs.Save();

        Debug.Log("ランキングを初期化しました");
    }
}