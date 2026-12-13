using UnityEngine;

public class JollyKeeper : MonoBehaviour
{
    public static JollyKeeper Instance { get; private set; }

    [SerializeField] ProgressBar uiElement;
    [SerializeField] int maxJolly = 100;
    int curJolly = 0;
    public int Jolliness
    {
        get => curJolly;
        set
        {
            curJolly = value;
            uiElement.UpdateBar(curJolly, maxJolly);
            if(curJolly >= maxJolly) GameMaster.Instance.EndGame(); 
        }
    }

    void Awake()
    {
        if(Instance != null)
        {
            Destroy(Instance.gameObject);
        }

        Instance = this;
    }
}
