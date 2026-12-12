using UnityEngine;

public class Bullet : MonoBehaviour
{
    [SerializeField] float speed;
    [SerializeField] float ttl;
    Rigidbody2D rb;

    void Awake()
    {
        rb = gameObject.GetComponent<Rigidbody2D>();
        
        Invoke(nameof(Die), ttl);
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        Die();
    }

    void OnDestroy()
    {
        CancelInvoke();
    }

    public void Fire(Vector3 from, Vector3 to)
    {
        Debug.Log(Vector3.Angle(from, to));

        Vector3 moveVector = from;
        moveVector = Vector3.RotateTowards(moveVector, to, 2.0f * Mathf.PI, int.MaxValue);
        moveVector.z = 0;
        moveVector = moveVector.normalized;
        moveVector *= speed;
        rb.linearVelocity = moveVector;
    }

    private void Die()
    {
        Destroy(gameObject);
    }
}
