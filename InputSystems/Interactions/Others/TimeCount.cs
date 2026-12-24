using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

public class TimeCount : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private TestInteractions testInteractions;
    [SerializeField] private TextMeshProUGUI timerText;

    [Header("Display Settings")]
    [SerializeField] private string prefix = "Hold Time: ";
    [SerializeField] private int decimals = 2;

    private InputAction targetAction;
    private float startTime;
    private bool isCounting;

    private void Start()
    {
        // Đổi sang action bạn muốn đo nếu cần (ví dụ Fire hoặc một action khác trên InputActions)
        targetAction = testInteractions.InputActions.Gameplay.Fire;

        targetAction.started += OnStarted;
        targetAction.canceled += OnCanceled;
    }

    private void OnDisable()
    {
        isCounting = false;

        if (targetAction == null) return;

        targetAction.started -= OnStarted;
        targetAction.canceled -= OnCanceled;
    }

    private void Update()
    {
        if (!isCounting) return;

        float elapsed = Mathf.Max(0f, Time.time - startTime);
        UpdateUI(elapsed);
    }

    private void OnStarted(InputAction.CallbackContext context)
    {
        startTime = Time.time;
        isCounting = true;
        UpdateUI(0f);
    }

    private void OnCanceled(InputAction.CallbackContext context)
    {
        isCounting = false;
        // Không cập nhật thêm và giữ nguyên giá trị hiện tại trên timerText
    }

    private void UpdateUI(float elapsed)
    {
        if (timerText == null) return;

        string format = $"F{Mathf.Clamp(decimals, 0, 4)}";
        timerText.text = $"{prefix}{elapsed.ToString(format)}s";
    }
}