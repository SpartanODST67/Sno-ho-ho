using TMPro;
using UnityEngine;

public class ScoreKeeper : MonoBehaviour
{
    const string HIGH_SCORE_KEY = "high-score";
    public static ScoreKeeper Instance { get; private set;}
    [SerializeField] TextMeshProUGUI uiText;

    private int score = 0;
    public int Score
    {
        get => score;
        set {
            score = value;
            if(uiText != null)
            {
                uiText.text = $"Score: {score:D6}";
            }
        }
    }


    void Awake()
    {
        if(Instance != null)
        {
            Destroy(Instance.gameObject);
        }

        Instance = this;
    }

    public int GetHighScore()
    {
        if(!PlayerPrefs.HasKey(HIGH_SCORE_KEY)) return 0;
        return PlayerPrefs.GetInt(HIGH_SCORE_KEY);
    }

    public void RecordHighScore()
    {
        if(GetHighScore() < score)
            PlayerPrefs.SetInt(HIGH_SCORE_KEY, score);                            
    }

}
