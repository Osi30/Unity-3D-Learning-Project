using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerControllerDemo : MonoBehaviour
{
    [SerializeField] private UISlideAndFade spacebar;
    [SerializeField] private UISlideAndFade touch;

    private DemoInputSystem inputSystem;

    private void Awake()
    {
        inputSystem = new();
    }

    private void OnEnable()
    {
        inputSystem.Gameplay.Enable();
        inputSystem.Gameplay.Jump.performed += OnJump;
    }

    private void OnDisable()
    {
        inputSystem.Gameplay.Jump.performed -= OnJump;
        inputSystem.Gameplay.Disable();
    }

    private void OnJump(InputAction.CallbackContext callbackContext)
    {
        ShowJumpUI(callbackContext);
    }

    private void ShowJumpUI(InputAction.CallbackContext callbackContext)
    {
        InputDevice input = callbackContext.control.device;

        if (input is Keyboard && spacebar != null)
            spacebar.TriggerMotion();
        else if (input is Touchscreen && touch != null)
            touch.TriggerMotion();
    }

    private void OnDestroy()
    {
        // Release Assets 
        inputSystem.Dispose();
    }
}
