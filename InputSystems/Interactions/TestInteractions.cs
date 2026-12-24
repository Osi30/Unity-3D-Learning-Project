using UnityEngine;
using UnityEngine.InputSystem;

public class TestInteractions : MonoBehaviour
{
    [SerializeField] private LogDisplay logDisplayManager;

    private TestInputActions inputActions;
    public TestInputActions InputActions => inputActions;

    private void Awake()
    {
        inputActions = new();
    }

    private void OnEnable()
    {
        inputActions.Enable();
        inputActions.Gameplay.Fire.started += OnFire;
        inputActions.Gameplay.Fire.performed += OnFire;
        inputActions.Gameplay.Fire.canceled += OnFire;
    }

    private void OnDisable()
    {
        inputActions.Gameplay.Fire.started -= OnFire;
        inputActions.Gameplay.Fire.performed -= OnFire;
        inputActions.Gameplay.Fire.canceled -= OnFire;
        inputActions.Disable();
    }

    private void OnFire(InputAction.CallbackContext context)
    {
        logDisplayManager.AddLog(context);
    }
}
