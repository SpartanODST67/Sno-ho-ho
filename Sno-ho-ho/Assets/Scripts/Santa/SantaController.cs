using System;
using System.Collections.Generic;
using UnityEngine;

public class SantaController : MonoBehaviour
{
    [SerializeField] SpriteRenderer sprite;
    [SerializeField] float speed = 5f;
    [SerializeField] float speedGrowth = .2f;
    [SerializeField] float maxSpeed = 10f;
    [SerializeField] float throwCoolDown = 3f;
    [SerializeField] float cooldownDecay = .1f;
    [SerializeField] float minThrowCooldown = .5f;

    [SerializeField] Sprite normalSprite;
    [SerializeField] Sprite throwSprite;
    [SerializeField] float throwFrames = .1f;

    [SerializeField] List<GameObject> presents = new();
    [SerializeField] Vector2 throwStrength;

    float timeToNextThrow = 0f;
    float elapsedTime = 0f;
    Rigidbody2D rb;

    void Awake()
    {
        rb = gameObject.GetComponent<Rigidbody2D>();
    }

    void Start()
    {
        rb.linearVelocity = Vector2.right * speed;
        timeToNextThrow += throwCoolDown;
    }

    void Update()
    {
        elapsedTime += Time.deltaTime;
        if(elapsedTime >= timeToNextThrow) {
            Throw();
            SpeedUp();
            Cooldown();
        }
    }

    private void Throw()
    {
        CancelInvoke(nameof(ResetSprite));

        GameObject newPresent = Instantiate(presents[UnityEngine.Random.Range(0, presents.Count)]);
        newPresent.transform.position = transform.position;

        Rigidbody2D presentBody = newPresent.GetComponent<Rigidbody2D>();
        presentBody.linearVelocity = rb.linearVelocity / 5f;
        presentBody.AddForce(Vector2.up * UnityEngine.Random.Range(throwStrength.x, throwStrength.y), ForceMode2D.Impulse);
        presentBody.angularVelocity = UnityEngine.Random.Range(throwStrength.x, throwStrength.y) * 10;
    
        sprite.sprite = throwSprite;
        Invoke(nameof(ResetSprite), throwFrames);
    }

    private void SpeedUp()
    {
        speed += speedGrowth;
        speed = Math.Min(speed, maxSpeed);
    }

    private void Cooldown()
    {
        timeToNextThrow += throwCoolDown;
        throwCoolDown -= cooldownDecay;
        throwCoolDown = Math.Max(throwCoolDown, minThrowCooldown);
    }

    public void Flip()
    {
        rb.linearVelocity = -rb.linearVelocity;
        sprite.flipX = !sprite.flipX;
    }

    private void ResetSprite()
    {
        sprite.sprite = normalSprite;
    }
}
