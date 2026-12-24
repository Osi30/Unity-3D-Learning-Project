using UnityEngine;
using UnityEngine.InputSystem;

public class ActionTypeTest : MonoBehaviour
{
    [Header("Manager Reference")]
    [SerializeField] private InputLogDisplayManager logManager;

    private Actions inputActions;
    public Actions InputActions => inputActions;

    private void Awake()
    {
        inputActions = new Actions();
        inputActions.Enable();
    }

    private void OnEnable()
    {
        // Register for Button 
        //inputActions.Gameplay.TestButton.started += LogInput;
        //inputActions.Gameplay.TestButton.performed += LogInput;
        //inputActions.Gameplay.TestButton.canceled += LogInput;

        // Register for Value
        //inputActions.Gameplay.TestValue.started += LogInput;
        //inputActions.Gameplay.TestValue.performed += LogInput;
        //inputActions.Gameplay.TestValue.canceled += LogInput;

        // Register for Pass Through
        inputActions.Gameplay.TestPassthrough.started += LogInput;
        inputActions.Gameplay.TestPassthrough.performed += LogInput;
        inputActions.Gameplay.TestPassthrough.canceled += LogInput;
    }

    // Unsubscribe to avoid memory leaks
    private void OnDisable()
    {
        //inputActions.Gameplay.TestButton.started -= LogInput;
        //inputActions.Gameplay.TestButton.performed -= LogInput;
        //inputActions.Gameplay.TestButton.canceled -= LogInput;

        //inputActions.Gameplay.TestValue.started -= LogInput;
        //inputActions.Gameplay.TestValue.performed -= LogInput;
        //inputActions.Gameplay.TestValue.canceled -= LogInput;

        inputActions.Gameplay.TestPassthrough.started -= LogInput;
        inputActions.Gameplay.TestPassthrough.performed -= LogInput;
        inputActions.Gameplay.TestPassthrough.canceled -= LogInput;

        inputActions.Disable();
    }

    private void LogInput(InputAction.CallbackContext context)
    {
        logManager.AddLog(context);
    }
}