using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

public class ProcessorDemo : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI txt_button;
    [SerializeField] private TextMeshProUGUI txt_value;

    private Inputs inputActions;

    private void Awake()
    {
        inputActions = new Inputs();
    }

    private void OnEnable()
    {
        inputActions.Enable();
        inputActions.Gameplay.Jump.performed += Jump_performed;
    }

    private void OnDisable()
    {
        inputActions.Gameplay.Jump.performed -= Jump_performed;
        inputActions.Disable();
    }

    private void Jump_performed(InputAction.CallbackContext obj)
    {
        float value = obj.action.ReadValue<float>();
        txt_button.text = value.ToString();
    }

    private void Update()
    {
        var processedValue = inputActions.Gameplay.Movement.ReadValue<Vector2>();
        txt_value.text = processedValue.ToString();
    }
}
