using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

public class ProcessorsUI : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI txt_value;
    [SerializeField] private TextMeshProUGUI txt_button;

    private Inputs inputActions;

    private void Awake()
    {
        inputActions = new Inputs();
    }

    private void OnEnable()
    {
        inputActions.Enable();
        inputActions.Original.Jump.performed += Jump_performed;
    }

    private void OnDisable()
    {
        inputActions.Original.Jump.performed -= Jump_performed;
        inputActions.Disable();
    }

    private void Jump_performed(InputAction.CallbackContext obj)
    {
        float value = obj.action.ReadValue<float>();
        txt_button.text = value.ToString();
    }

    private void Update()
    {
        var processedValue = inputActions.Original.Movement.ReadValue<Vector2>();
        txt_value.text = processedValue.ToString();
    }
}
