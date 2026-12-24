using System.Collections.Generic;
using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

public class LogDisplay : MonoBehaviour
{
    [Header("UI Settings")]
    [Tooltip("Danh sách các ô TextMeshProUGUI trong Panel. Số lượng ô này chính là giới hạn hiển thị tối đa!")]
    [SerializeField] private List<TextMeshProUGUI> textSlots;
    [SerializeField] private float fadeDuration = 0.25f;
    [SerializeField] private int timeDecimals = 2;

    private class LogData
    {
        public string message;
    }

    private readonly List<LogData> activeLogs = new();

    // Lưu mốc Time.time lúc phase chuyển sang Started cho từng action (hoặc key action+control)
    private readonly Dictionary<string, float> startedTimestamps = new();

    public void AddLog(InputAction.CallbackContext context)
    {
        if (textSlots == null || textSlots.Count == 0) return;

        string colorHex = context.phase switch
        {
            InputActionPhase.Started => "yellow",
            InputActionPhase.Performed => "green",
            InputActionPhase.Canceled => "red",
            _ => "white"
        };

        string actionName = context.action != null ? context.action.name : "Unknown Action";
        string key = GetTrackingKey(context);
        float currentTime = Time.time;
        float elapsedSinceStarted = 0f;

        if (context.phase == InputActionPhase.Started)
        {
            startedTimestamps[key] = currentTime;
            elapsedSinceStarted = 0f;
        }
        else if (startedTimestamps.TryGetValue(key, out float startTime))
        {
            elapsedSinceStarted = Mathf.Max(0f, currentTime - startTime);

            // Nếu phase kết thúc chu kỳ (Performed hoặc Canceled), có thể giữ hoặc xóa mốc tùy nhu cầu test.
            // Ở đây giữ lại nếu bạn muốn xem tiếp, hoặc xóa khi Canceled để chu kỳ mới sạch sẽ.
            if (context.phase == InputActionPhase.Canceled)
            {
                startedTimestamps.Remove(key);
            }
        }

        string format = $"F{Mathf.Clamp(timeDecimals, 0, 4)}";
        string elapsedText = elapsedSinceStarted.ToString(format);
        string currentTimeText = currentTime.ToString(format);

        string logMessage =
            $"<b>{actionName}</b> - Phase: <color={colorHex}><b>{context.phase}</b></color> " +
            $"- SinceStart: <b>{elapsedText}s</b> - Time: {currentTimeText}s";

        activeLogs.Add(new LogData { message = logMessage });

        if (activeLogs.Count > textSlots.Count)
        {
            activeLogs.RemoveAt(0);
        }

        RefreshUI();
    }

    private static string GetTrackingKey(InputAction.CallbackContext context)
    {
        string actionId = context.action != null ? context.action.id.ToString() : "NoAction";
        string controlPath = context.control != null ? context.control.path : "NoControl";
        return $"{actionId}|{controlPath}";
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
                    canvasGroup.DOFade(1f, fadeDuration);
                }
            }
            else
            {
                if (slot.gameObject.activeSelf)
                {
                    canvasGroup.DOFade(0f, fadeDuration).OnComplete(() =>
                    {
                        slot.gameObject.SetActive(false);
                    });
                }
            }
        }
    }

    public void ClearLogs()
    {
        activeLogs.Clear();
        startedTimestamps.Clear();

        foreach (var slot in textSlots)
        {
            if (slot == null) continue;

            if (!slot.TryGetComponent<CanvasGroup>(out var canvasGroup))
            {
                canvasGroup = slot.gameObject.AddComponent<CanvasGroup>();
            }

            canvasGroup.DOKill();
            canvasGroup.DOFade(0f, fadeDuration).OnComplete(() =>
            {
                slot.gameObject.SetActive(false);
            });
        }
    }
}
