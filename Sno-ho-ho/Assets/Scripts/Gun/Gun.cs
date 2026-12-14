using System.Collections;
using UnityEngine;

public class Gun : MonoBehaviour
{
    [SerializeField] GameObject bullet;
    [SerializeField] float cooldown = .5f;
    [SerializeField] Animator animator;
    [SerializeField] PitchShiftedAudio shiftedAudio;
    bool isOnCooldown = false;

    public void Fire(Vector2 targetPosition)
    {
        if(isOnCooldown) return;

        Vector2 currentPosition = gameObject.transform.position;
        GameObject go = Instantiate(bullet);
        go.transform.position = currentPosition;
        
        Bullet newBullet = go.GetComponent<Bullet>();
        Vector3 dir = targetPosition - currentPosition;
        float angle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;
        newBullet.Fire(angle);

        shiftedAudio.Play();
        animator.SetBool("IsThrowing", true);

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

        animator.SetBool("IsThrowing", false);
        isOnCooldown = false;
    }
}
