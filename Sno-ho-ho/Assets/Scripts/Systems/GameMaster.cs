using UnityEngine;

public class GameMaster : MonoBehaviour
{
    public static GameMaster Instance { get; private set; }

    PlayerInput playerInput;
    SantaController santa;

    void Awake()
    {
        if(Instance != null)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    void Start()
    {
        StartGame();
    }

    public void StartGame()
    {
        FindImportantObjects();
        playerInput.enabled = false;
        santa.enabled = false;

        ScreenTransaction.Instance.Transition(new Vector3(0, -1080, 0), () =>
        {
            playerInput.enabled = true;
            santa.enabled = true;
        });
    }

    public void EndGame()
    {
        FindImportantObjects();
        playerInput.enabled = false;
        santa.enabled = false;
        ScreenTransaction.Instance.Transition(Vector3.zero, () =>
        {
            
        });
    }

    private void FindImportantObjects()
    {
        playerInput = GameObject.Find("Player Input").GetComponent<PlayerInput>();
        santa = GameObject.Find("Santa").GetComponent<SantaController>();        
    }
}
