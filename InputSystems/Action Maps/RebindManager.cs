using System.IO;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

public class RebindManager : MonoBehaviour
{
    [Tooltip("Display UI")]
    [SerializeField] private TextMeshProUGUI jumpButtonText;
    [SerializeField] private TextMeshProUGUI jumpGamelayText;
    [SerializeField] private TextMeshProUGUI jumpUI;

    [SerializeField] private InputManager inputManager;

    private DemoInputActions inputActions;
    private InputActionRebindingExtensions.RebindingOperation rebindingOp;
    private string FilePath => Path.Combine(Application.persistentDataPath, "controls_config.json");

    public void StartRebindingJump(int bindingIndex)
    {
        var jumpAction = inputActions.Land.Jump;

        jumpAction.Disable();
        jumpButtonText.text = "< Press any key... >";

        rebindingOp = jumpAction.PerformInteractiveRebinding(bindingIndex)
            .WithCancelingThrough("<Keyboard>/escape")
            .OnComplete(operation =>
            {
                jumpAction.Enable();
                operation.Dispose();
                rebindingOp = null;

                UpdateUI(bindingIndex);
                SaveBindings();
            })
            .OnCancel(operation =>
            {
                jumpAction.Enable();
                operation.Dispose();
                rebindingOp = null;
                UpdateUI(bindingIndex);
            })
            .Start();
    }

    private void OnDisable()
    {
        rebindingOp?.Cancel();
        rebindingOp?.Dispose();
        rebindingOp = null;
    }

    private void SaveBindings()
    {
        string json = inputActions.Land.Get().SaveBindingOverridesAsJson();
        File.WriteAllText(FilePath, json);
    }

    private void UpdateUI(int bindingIndex = 0)
    {
        string keyName = inputActions.Land.Jump.GetBindingDisplayString(bindingIndex);
        jumpButtonText.text = keyName;
        jumpGamelayText.text = keyName;
        jumpUI.text = "Jump: " + keyName;
    }

    private void Start()
    {
        inputActions = inputManager.InputActions;
        LoadCustomBindings();
        UpdateUI();
    }

    private void LoadCustomBindings()
    {
        if (File.Exists(FilePath))
        {
            string json = File.ReadAllText(FilePath);
            inputActions.asset.LoadBindingOverridesFromJson(json);
        }
    }
}
