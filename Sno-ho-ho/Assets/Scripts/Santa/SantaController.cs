using System.Collections;
using UnityEngine;

public class SantaController : MonoBehaviour
{
    [SerializeField] SpriteRenderer sprite;
    [SerializeField] float speed;

    float elapsedTime = 0f;
    Rigidbody2D rb;

    void Awake()
    {
        rb = gameObject.GetComponent<Rigidbody2D>();
    }

    void Start()
    {
        rb.linearVelocity = Vector2.right * speed;
    }

    void Update()
    {
        elapsedTime += Time.deltaTime;
    }

    public void Flip()
    {
        rb.linearVelocity = -rb.linearVelocity;
        sprite.flipY = !sprite.flipY;
    }
}
