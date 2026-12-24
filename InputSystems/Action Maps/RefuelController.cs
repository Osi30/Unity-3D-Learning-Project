using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class RefuelController : MonoBehaviour
{
    [Header("UI References")]
    [Tooltip("Slider UI")]
    [SerializeField] private Slider progressSlider;

    [Tooltip("Fill Image of Slider")]
    [SerializeField] private Image fillImage;

    [Header("Progress Colors")]
    [Tooltip("In Progress Color")]
    [SerializeField] private Color normalColor = Color.yellow;

    [Tooltip("Success Color")]
    [SerializeField] private Color fullColor = Color.green;

    [Header("Settings")]
    [Tooltip("Progress Duration")]
    [SerializeField] private float refuelDuration = 2f;

    [SerializeField] private InputManager inputManager;

    private DemoInputActions inputActions;
    private float currentHoldTime = 0f;
    private bool isRefueling = false;

    private void Start()
    {
        inputActions = inputManager.InputActions;
        inputActions.Underwater.Refuel.started += OnRefuelStarted;
        inputActions.Underwater.Refuel.canceled += OnRefuelCanceled;
    }

    private void OnDisable()
    {
        inputActions.Underwater.Refuel.started -= OnRefuelStarted;
        inputActions.Underwater.Refuel.canceled -= OnRefuelCanceled;
    }

    private void Update()
    {
        if (isRefueling)
        {
            currentHoldTime += Time.deltaTime;

            // 0 ~ 1
            float progress = Mathf.Clamp01(currentHoldTime / refuelDuration);

            // Save progress to UI Slider
            if (progressSlider != null)
                progressSlider.value = progress;

            // Check the time
            if (currentHoldTime >= refuelDuration)
                CompleteRefueling();
        }
    }

    private void OnRefuelStarted(InputAction.CallbackContext context) => isRefueling = true;

    private void OnRefuelCanceled(InputAction.CallbackContext context) => ResetRefueling();

    private void CompleteRefueling()
    {
        isRefueling = false;

        if (fillImage != null)
            fillImage.color = fullColor;
    }

    private void ResetRefueling()
    {
        isRefueling = false;
        currentHoldTime = 0f;

        // Reset Slider value to 0
        if (progressSlider != null)
            progressSlider.value = 0f;

        // Back to original color
        if (fillImage != null)
            fillImage.color = normalColor;
    }

}
