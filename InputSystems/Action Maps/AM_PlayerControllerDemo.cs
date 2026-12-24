using UnityEngine;
using UnityEngine.InputSystem;

public class AM_PlayerControllerDemo : MonoBehaviour
{
    [SerializeField] private UISlideAndFade jumpUI;
    [SerializeField] private InputManager inputManager;

    private DemoInputActions inputSystem;

    private void Start()
    {
        inputSystem = inputManager.InputActions;
        inputSystem.Land.Jump.performed += OnJump;
    }

    private void OnDisable()
    {
        inputSystem.Land.Jump.performed -= OnJump;
    }

    private void OnJump(InputAction.CallbackContext callbackContext)
    {
        jumpUI.TriggerMotion();
    }

    private void OnDestroy()
    {
        // Release Assets 
        inputSystem.Dispose();
    }
}
