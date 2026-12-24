using UnityEngine;
using UnityEngine.InputSystem;

public class UIDisplay : MonoBehaviour
{
    [SerializeField] private TestInteractions actionTypeTest;
    [SerializeField] private LogDisplay logDisplay;

    private TestInputActions _gameInput;

    private void Start()
    {
        _gameInput = actionTypeTest.InputActions;
        EnableNormalBindings();
    }

    private void OnDisable()
    {
        DisableNormalBindings();
    }

    #region Normal Bindings

    [SerializeField] private KeyVisual spaceClickUI;

    private void EnableNormalBindings()
    {
        _gameInput.UI.Btn_Space.started += OnSpaceStarted;
        _gameInput.UI.Btn_Space.canceled += OnSpaceCanceled;

        _gameInput.UI.Clear.performed += OnClear;
    }

    private void DisableNormalBindings()
    {
        _gameInput.UI.Btn_Space.started -= OnSpaceStarted;
        _gameInput.UI.Btn_Space.canceled -= OnSpaceCanceled;

        _gameInput.UI.Clear.performed -= OnClear;
    }

    private void OnSpaceStarted(InputAction.CallbackContext context) => spaceClickUI.SetPressed(true);

    private void OnSpaceCanceled(InputAction.CallbackContext context) => spaceClickUI.SetPressed(false);

    private void OnClear(InputAction.CallbackContext context)
    {
        logDisplay.ClearLogs();
    }

    #endregion
}
