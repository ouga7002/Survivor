
using UnityEngine;

public class RankingListUI : MonoBehaviour
{
    [Header("ランキングの行（1位～10位）")]
    [SerializeField] private RankingRowUI[] rankingRows;

    [Header("表示設定")]
    [SerializeField] private float rowSpacing = 50f;

    // ランキングを表示する
    public void ShowRanking()
    {
        // 保存されているランキングを取得
        var entries = RankingManager.GetRanking();

        for (int i = 0; i < rankingRows.Length; i++)
        {
            // 行が設定されていなければスキップ
            if (rankingRows[i] == null)
                continue;

            if (i < entries.Count)
            {
                // 順位・名前・スコアを同じデータから取得
                var entry = entries[i];

                rankingRows[i].gameObject.SetActive(true);

                // 上から順番に配置
                rankingRows[i].SetRowPosition(-i * rowSpacing);

                // 同じプレイヤーの名前とスコアをセット
                rankingRows[i].SetData(
                    i + 1,
                    entry.playerName,
                    entry.score
                );
            }
            else
            {
                // データがない順位は非表示
                rankingRows[i].gameObject.SetActive(false);
            }
        }
    }
}
