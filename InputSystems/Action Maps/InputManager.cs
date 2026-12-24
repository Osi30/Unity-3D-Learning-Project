using UnityEngine;

public class InputManager : MonoBehaviour
{
    private DemoInputActions inputActions;
    public DemoInputActions InputActions => inputActions;

    private void Awake()
    {
        inputActions = new DemoInputActions();
    }

    private void OnEnable()
    {
        inputActions.Enable();
    }

    private void OnDisable()
    {
        inputActions.Disable();
    }

    public void TogglePauseMenu(int index)
    {
        switch (index)
        {
            case 0:
                SetGameplayState();
                break;
            case 1:
                SetUIState();
                break;
            case 2:
                SetUnderwaterState();
                break;

        }
    }

    private void SetGameplayState()
    {
        inputActions.UI.Disable();
        inputActions.Underwater.Disable();
        inputActions.Land.Enable();
    }

    private void SetUIState()
    {
        inputActions.Land.Disable();
        inputActions.Underwater.Disable();
        inputActions.UI.Enable();
    }

    private void SetUnderwaterState()
    {
        inputActions.Land.Disable();
        inputActions.UI.Disable();
        inputActions.Underwater.Enable();
    }

}
