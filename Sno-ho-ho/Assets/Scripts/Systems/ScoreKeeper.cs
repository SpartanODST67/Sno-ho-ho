using TMPro;
using UnityEngine;

public class ScoreKeeper : MonoBehaviour
{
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


}
