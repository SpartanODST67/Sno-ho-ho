using System.Collections;
using UnityEngine;

public class Gun : MonoBehaviour
{
    [SerializeField] GameObject bullet;
    [SerializeField] float cooldown = .5f;
    bool isOnCooldown = false;

    public void Fire(Vector2 targetPosition)
    {
        if(isOnCooldown) return;

        Vector2 currentPosition = gameObject.transform.position;
        GameObject go = Instantiate(bullet);
        go.transform.position = currentPosition;
        
        Bullet newBullet = go.GetComponent<Bullet>();
        newBullet.Fire(currentPosition, targetPosition);

        isOnCooldown = true;
        StartCoroutine(nameof(cooldownCoroutine));
    }

    IEnumerator cooldownCoroutine()
    {
        float elapsedTime = 0.0f;

        while(elapsedTime < cooldown)
        {
            yield return null;
            elapsedTime += Time.deltaTime;
        }

        isOnCooldown = false;
    }
}
