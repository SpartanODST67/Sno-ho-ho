using System;
using UnityEngine;

public class PlayerController : MonoBehaviour
{
    [SerializeField] float speed = 5f;
    [SerializeField] Gun gun;
    [SerializeField] Animator animator;
    [SerializeField] SpriteRenderer sprite;

    private Rigidbody2D rb;
    public Gun Gun { get => gun; }

    void Awake()
    {
        rb = gameObject.GetComponent<Rigidbody2D>();
    }

    public void Move(Vector2 movementVector)
    {
        rb.linearVelocityX = movementVector.normalized.x * speed;
    
        if(movementVector.normalized.x < 0) sprite.flipX = true;
        else sprite.flipX = false;
    }

    void FixedUpdate()
    {
        animator.SetFloat("Speed", Mathf.Abs(rb.linearVelocityX));
    }
}
