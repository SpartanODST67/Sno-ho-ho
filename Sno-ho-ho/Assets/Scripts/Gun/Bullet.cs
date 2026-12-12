using UnityEngine;

public class Bullet : MonoBehaviour
{
    [SerializeField] float speed;
    [SerializeField] float ttl;
    [SerializeField] ParticleSystem hitParticle;
    Rigidbody2D rb;

    void Awake()
    {
        rb = gameObject.GetComponent<Rigidbody2D>();
        
        Invoke(nameof(Die), ttl);
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if(collision.gameObject.TryGetComponent(out Present present))
        {
            present.Hit();
            GameObject go = Instantiate(hitParticle.gameObject);
            go.transform.position = transform.position;
            go.GetComponent<ParticleSystem>().Play();
        }

        Die();
    }

    void OnDestroy()
    {
        CancelInvoke();
    }

    public void Fire(float angle)
    {
        rb.linearVelocity = Quaternion.AngleAxis(angle, Vector3.forward) * (Vector3.right * speed);
    }

    private void Die()
    {
        Destroy(gameObject);
    }
}
