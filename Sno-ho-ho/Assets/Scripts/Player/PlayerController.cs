using UnityEngine;

public class PlayerController : MonoBehaviour
{
    [SerializeField] float speed = 5f;
    [SerializeField] Gun gun;
    private Rigidbody2D rb;
    public Gun Gun { get => gun; }

    void Awake()
    {
        rb = gameObject.GetComponent<Rigidbody2D>();
    }

    public void Move(Vector2 movementVector)
    {
        rb.linearVelocityX = movementVector.normalized.x * speed;
    }
}
