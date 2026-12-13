using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class EndMenu : MonoBehaviour
{
    [SerializeField] TextMeshProUGUI highScoreText;
    [SerializeField] Button replayButton;

    public void Enable()
    {
        for(int i = 0; i < gameObject.transform.childCount; i++)
        {
            gameObject.transform.GetChild(i).gameObject.SetActive(true);
        }

        highScoreText.text = $"High Score: {ScoreKeeper.Instance.GetHighScore():D6}";

        replayButton.onClick.AddListener(Replay);
    }

    void OnDisable()
    {
        replayButton.onClick.RemoveListener(Replay);
    }

    public void Replay()
    {
        SceneManager.LoadScene(0);
    }
}
