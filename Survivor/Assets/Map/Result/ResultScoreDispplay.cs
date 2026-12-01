using UnityEngine;
using TMPro;

public class ResultScoreDisplay : MonoBehaviour
{
    [SerializeField] private TMP_Text scoreText;

    void Start()
    {
        scoreText.text = "SCORE : " + ScoreData.TotalScore.ToString("N0");
    }
}