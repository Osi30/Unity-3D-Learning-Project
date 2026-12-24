using UnityEngine;

public class Input : MonoBehaviour
{
    private PlayerActionsTest inputActions;
    public PlayerActionsTest InputActions => inputActions;

    private void Awake()
    {
        inputActions = new PlayerActionsTest();
    }

    private void OnEnable()
    {
        inputActions.Enable();
    }

    private void OnDisable()
    {
        inputActions.Disable();
    }
}
