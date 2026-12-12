using UnityEngine;

public class SantaBoundary : MonoBehaviour
{
    void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.gameObject.TryGetComponent(out SantaController santa))
        {
            santa.Flip();
        }
    }
}
