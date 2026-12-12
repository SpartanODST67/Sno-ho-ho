using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerInput : MonoBehaviour
{
    private InputAction moveAction;
    private InputAction attackAction;

    private PlayerController puppet;

    void Awake()
    {
        moveAction = InputSystem.actions.FindAction("move");
        attackAction = InputSystem.actions.FindAction("attack");

        puppet = GameObject.Find("Player").GetComponent<PlayerController>();
    }

    void OnEnable()
    {
        attackAction.performed += AttackAction;
    }

    void OnDisable()
    {
        attackAction.performed -= AttackAction;
    }

    void FixedUpdate()
    {
        puppet.Move(moveAction.ReadValue<Vector2>());
    }

    void AttackAction(InputAction.CallbackContext context)
    {
        if(Mouse.current == null) return;

        Vector3 pos = Camera.main.ScreenToWorldPoint(Mouse.current.position.ReadValue());
        puppet.Gun.Fire(pos);
    }
}
