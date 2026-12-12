using UnityEngine;

public class PlayerController : MonoBehaviour
{
    [SerializeField] float speed = 5f;
    private Rigidbody2D rb;

    void Awake()
    {
        rb = gameObject.GetComponent<Rigidbody2D>();
    }

    public void Move(Vector2 movementVector)
    {
        rb.linearVelocityX = movementVector.normalized.x * speed;
    }
}
