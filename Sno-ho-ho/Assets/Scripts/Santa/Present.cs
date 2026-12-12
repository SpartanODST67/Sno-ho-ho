using UnityEngine;

public class Present : MonoBehaviour
{

    [SerializeField] ParticleSystem hitParticle;
    [SerializeField] int score = 10;
    public int Score { get => score; }

    [SerializeField] int jolliness = 10;
    public int Jolliness { get => jolliness; }

    public void Hit()
    {
        ScoreKeeper.Instance.Score += score;
        GameObject go = Instantiate(hitParticle.gameObject);
        go.transform.position = transform.position;
        go.GetComponent<ParticleSystem>().Play();

        Destroy(gameObject);
    }
}
