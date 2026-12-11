using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// ランキング一覧を管理するクラス
/// 保存データを取得してTOP10を自動生成する
/// </summary>
public class RankingListUI : MonoBehaviour
{
    [Header("ランキング行のPrefab")]
    [SerializeField] private RankingRowUI rowPrefab;

    [Header("ランキング行を生成する場所")]
    [SerializeField] private Transform contentRoot;

    [Header("表示する最大人数")]
    [SerializeField] private int displayCount = 10;

    /// <summary>
    /// ランキングを更新して表示する
    /// </summary>
    public void RefreshRanking()
    {
        if (rowPrefab == null || contentRoot == null)
        {
            Debug.LogError("RankingListUIのPrefabまたはContent Rootが未設定です。");
            return;
        }

        // 以前のランキング表示を削除
        for (int i = contentRoot.childCount - 1; i >= 0; i--)
        {
            Destroy(contentRoot.GetChild(i).gameObject);
        }

        // 保存されているランキングを取得
        List<RankingEntry> entries = RankingManager.GetRanking();

        // TOP10を生成
        for (int i = 0; i < displayCount; i++)
        {
            RankingRowUI row = Instantiate(rowPrefab, contentRoot);
            int rank = i + 1;

            if (i < entries.Count)
            {
                row.SetData(rank, entries[i].playerName, entries[i].score);
            }
            else
            {
                // 記録がない順位はランクのみ表示
                row.SetEmpty(rank);
            }
        }

        Debug.Log("ランキングを更新しました。");
    }
}