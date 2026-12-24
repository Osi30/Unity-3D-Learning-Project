using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

public class UITests : MonoBehaviour
{
    [SerializeField] private ActionTypeTest actionTypeTest;

    private Actions _gameInput;

    private void Start()
    {
        _gameInput = actionTypeTest.InputActions;
        EnableInitialStates();
        EnableNormalBindings();
    }

    private void OnDisable()
    {
        DisableInitialStates();
        DisableNormalBindings();
    }

    #region Initial States

    [Header("Initial States UI References")]
    [SerializeField] private TextMeshProUGUI enableUI;
    [SerializeField] private TextMeshProUGUI disableUI;

    private void EnableInitialStates()
    {
        _gameInput.UI.ToggleMenu.performed += OnToggleMenu;
    }

    private void DisableInitialStates()
    {
        _gameInput.UI.ToggleMenu.performed -= OnToggleMenu;
    }

    private void OnToggleMenu(InputAction.CallbackContext context)
    {
        // Disable gameplay
        if (_gameInput.Gameplay.enabled)
        {
            _gameInput.Gameplay.Disable();
            enableUI.enabled = false;
            disableUI.enabled = true;
        }

        // Enable gameplay
        else
        {
            _gameInput.Gameplay.Enable();
            enableUI.enabled = true;
            disableUI.enabled = false;
        }

    }

    #endregion

    #region Normal Bindings

    [SerializeField] private KeyVisual rightClickUI;
    [SerializeField] private KeyVisual enterUI;

    private void EnableNormalBindings()
    {
        _gameInput.UI.Btn_Space.started += OnSpaceStarted;
        _gameInput.UI.Btn_Space.canceled += OnSpaceCanceled;

        _gameInput.UI.Btn_Enter.started += OnEnterStarted;
        _gameInput.UI.Btn_Enter.canceled += OnEnterCanceled;
    }

    private void DisableNormalBindings()
    {
        _gameInput.UI.Btn_Space.started -= OnSpaceStarted;
        _gameInput.UI.Btn_Space.canceled -= OnSpaceCanceled;

        _gameInput.UI.Btn_Enter.started -= OnEnterStarted;
        _gameInput.UI.Btn_Enter.canceled -= OnEnterCanceled;
    }

    private void OnSpaceStarted(InputAction.CallbackContext context) => rightClickUI.SetPressed(true);

    private void OnSpaceCanceled(InputAction.CallbackContext context) => rightClickUI.SetPressed(false);

    private void OnEnterStarted(InputAction.CallbackContext context) => enterUI.SetPressed(true);

    private void OnEnterCanceled(InputAction.CallbackContext context) => enterUI.SetPressed(false);

    #endregion

}
