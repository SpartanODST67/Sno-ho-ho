using UnityEngine;

public class Present : MonoBehaviour
{
    [SerializeField] int score = 10;
    public int Score { get => score; }

    [SerializeField] int jolliness = 10;
    public int Jolliness { get => jolliness; }

    public void Hit()
    {
        ScoreKeeper.Instance.Score += score;
        Destroy(gameObject);
    }
}
