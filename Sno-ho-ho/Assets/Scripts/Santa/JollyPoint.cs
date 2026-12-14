using UnityEngine;

public class JollyPoint : MonoBehaviour
{
    void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.gameObject.TryGetComponent(out Present present)) {
            JollyKeeper.Instance.Jolliness += present.Jolliness;
            present.ScoreFX();
            Destroy(present.gameObject);
        }
    }
}
