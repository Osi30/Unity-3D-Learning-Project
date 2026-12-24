using System.Collections.Generic;
using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

public class InputLogDisplayManager : MonoBehaviour
{
    [Header("UI Settings")]
    [Tooltip("Danh sách các ô TextMeshProUGUI trong Panel. Số lượng ô này chính là giới hạn hiển thị tối đa!")]
    [SerializeField] private List<TextMeshProUGUI> textSlots;
    [SerializeField] private float fadeDuration = 0.25f;

    private class LogData
    {
        public string message;
    }

    private readonly List<LogData> activeLogs = new();

    // Nhận trực tiếp context và tự phân loại bên trong này
    public void AddLog(InputAction.CallbackContext context)
    {
        if (textSlots == null || textSlots.Count == 0) return;

        // 1. Tự phân loại màu sắc theo Phase
        string colorHex = context.phase switch
        {
            InputActionPhase.Started => "yellow",
            InputActionPhase.Performed => "green",
            InputActionPhase.Canceled => "red",
            _ => "white"
        };

        // 2. Bóc tách thông tin từ context
        string actionName = context.action != null ? context.action.name : "Unknown Action";
        string deviceName = (context.control != null && context.control.device != null) ? context.control.device.name : "Unknown Device";

        string logMessage = $"<b>{actionName}</b> - Phase: <color={colorHex}><b>{context.phase}</b></color> - Device: {deviceName}";

        // 3. Thêm vào danh sách active logs
        activeLogs.Add(new LogData { message = logMessage });

        // Nếu vượt quá giới hạn số lượng textSlots, xóa dòng cũ nhất (hiệu ứng trôi danh sách)
        if (activeLogs.Count > textSlots.Count)
        {
            activeLogs.RemoveAt(0);
        }

        RefreshUI();
    }

    private void RefreshUI()
    {
        for (int i = 0; i < textSlots.Count; i++)
        {
            var slot = textSlots[i];
            if (slot == null) continue;

            if (!slot.TryGetComponent<CanvasGroup>(out var canvasGroup))
            {
                canvasGroup = slot.gameObject.AddComponent<CanvasGroup>();
            }

            if (i < activeLogs.Count)
            {
                var log = activeLogs[i];
                slot.text = log.message;

                if (!slot.gameObject.activeSelf)
                {
                    slot.gameObject.SetActive(true);
                    canvasGroup.alpha = 0f;
                    canvasGroup.DOFade(1f, fadeDuration); // Hiệu ứng hiện dần (Fade In)
                }
            }
            else
            {
                if (slot.gameObject.activeSelf)
                {
                    canvasGroup.DOFade(0f, fadeDuration).OnComplete(() =>
                    {
                        slot.gameObject.SetActive(false); // Hiệu ứng biến mất (Fade Out) rồi ẩn đi
                    });
                }
            }
        }
    }

    [Header("Debug / Controls")]
    [SerializeField] private bool clearLogs;

    private void Update()
    {
        // Kiểm tra nếu biến được bật trên Inspector thì gọi hàm ClearLogs và tự động tắt lại biến
        if (clearLogs)
        {
            clearLogs = false;
            ClearLogs();
        }
    }

    /// <summary>
    /// Xóa sạch dữ liệu log và thực hiện hiệu ứng ẩn toàn bộ các text slot
    /// </summary>
    public void ClearLogs()
    {
        activeLogs.Clear();

        foreach (var slot in textSlots)
        {
            if (slot == null) continue;

            if (!slot.TryGetComponent<CanvasGroup>(out var canvasGroup))
            {
                canvasGroup = slot.gameObject.AddComponent<CanvasGroup>();
            }

            // Hủy các tween đang chạy trước đó (tránh xung đột DOTween) và làm mờ rồi ẩn đi
            canvasGroup.DOKill();
            canvasGroup.DOFade(0f, fadeDuration).OnComplete(() =>
            {
                slot.gameObject.SetActive(false);
            });
        }
    }
}