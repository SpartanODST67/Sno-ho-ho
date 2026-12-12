using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerInput : MonoBehaviour
{
    private InputAction moveAction;
    private PlayerController puppet;

    void Awake()
    {
        moveAction = InputSystem.actions.FindAction("move");
    
        puppet = GameObject.Find("Player").GetComponent<PlayerController>();
    }

    void FixedUpdate()
    {
        puppet.Move(moveAction.ReadValue<Vector2>());
    }
}
