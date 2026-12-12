using UnityEngine;

public class Gun : MonoBehaviour
{
    public void Fire(Vector2 position)
    {
        Debug.Log(position.ToString());
    }
}
