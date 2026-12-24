using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

public class UITest : MonoBehaviour
{
    [SerializeField] private Input input;

    private PlayerActionsTest _gameInput;

    private void Start()
    {
        _gameInput = input.InputActions;
        EnableInitialStates();
        EnableNormalBindings();
        Enable1DAxisBindings();
        EnableButtonOneBindings();
        EnableArrowBindings();
        Enable3DMovementBindings();
    }

    private void OnDisable()
    {
        DisableInitialStates();
        Disable3DMovementBindings();
        DisableArrowBindings();
        DisableButtonOneBindings();
        Disable1DAxisBindings();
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

    [Header("Normal UI References")]
    [SerializeField] private KeyVisual normalUI;

    private void EnableNormalBindings()
    {
        _gameInput.NotDisable.Btn_Space.started += OnFireStarted;
        _gameInput.NotDisable.Btn_Space.canceled += OnFireCanceled;
    }

    private void DisableNormalBindings()
    {
        _gameInput.NotDisable.Btn_Space.started -= OnFireStarted;
        _gameInput.NotDisable.Btn_Space.canceled -= OnFireCanceled;
    }

    private void OnFireStarted(InputAction.CallbackContext context) => normalUI.SetPressed(true);

    private void OnFireCanceled(InputAction.CallbackContext context) => normalUI.SetPressed(false);

    #endregion

    #region 1D Axis Bindings

    [Header("1D UI References")]
    [SerializeField] private KeyVisual positiveUI;
    [SerializeField] private KeyVisual negativeUI;

    private void Enable1DAxisBindings()
    {
        _gameInput.NotDisable.Btn_A.started += OnGlideStarted;
        _gameInput.NotDisable.Btn_A.canceled += OnGlideCanceled;

        _gameInput.NotDisable.Btn_D.started += OnGlideOppStarted;
        _gameInput.NotDisable.Btn_D.canceled += OnGlideOppCanceled;
    }

    private void Disable1DAxisBindings()
    {
        _gameInput.NotDisable.Btn_A.started -= OnGlideStarted;
        _gameInput.NotDisable.Btn_A.canceled -= OnGlideCanceled;

        _gameInput.NotDisable.Btn_D.started -= OnGlideOppStarted;
        _gameInput.NotDisable.Btn_D.canceled -= OnGlideOppCanceled;
    }

    private void OnGlideStarted(InputAction.CallbackContext context) => negativeUI.SetPressed(true);

    private void OnGlideCanceled(InputAction.CallbackContext context) => negativeUI.SetPressed(false);

    private void OnGlideOppStarted(InputAction.CallbackContext context) => positiveUI.SetPressed(true);

    private void OnGlideOppCanceled(InputAction.CallbackContext context) => positiveUI.SetPressed(false);

    #endregion

    #region Button With One Modifier

    [Header("Button with One Modifier UI References")]
    [SerializeField] private KeyVisual btn_onemodifierUI;
    [SerializeField] private KeyVisual btn_onebuttonUI;

    private void EnableButtonOneBindings()
    {
        _gameInput.NotDisable.Shift.performed += OnModifierPunch;
        _gameInput.NotDisable.Btn_C.performed += OnButtonPunch;
        _gameInput.NotDisable.Shift.canceled += OnCancelledModifierPunch;
        _gameInput.NotDisable.Btn_C.canceled += OnCancelledButtonPunch;
    }

    private void DisableButtonOneBindings()
    {
        _gameInput.NotDisable.Shift.performed -= OnModifierPunch;
        _gameInput.NotDisable.Btn_C.performed -= OnButtonPunch;
        _gameInput.NotDisable.Shift.canceled -= OnCancelledModifierPunch;
        _gameInput.NotDisable.Btn_C.canceled -= OnCancelledButtonPunch;
    }

    private void OnModifierPunch(InputAction.CallbackContext _) => btn_onemodifierUI.SetPressed(true);

    private void OnCancelledModifierPunch(InputAction.CallbackContext _) => btn_onemodifierUI.SetPressed(false);

    private void OnButtonPunch(InputAction.CallbackContext _) => btn_onebuttonUI.SetPressed(true);

    private void OnCancelledButtonPunch(InputAction.CallbackContext _) => btn_onebuttonUI.SetPressed(false);

    #endregion

    #region Arrow Bindings (Left, Right, Up, Down)

    [Header("Arrow UI References")]
    [SerializeField] private KeyVisual leftArrowUI;
    [SerializeField] private KeyVisual rightArrowUI;
    [SerializeField] private KeyVisual upArrowUI;
    [SerializeField] private KeyVisual downArrowUI;

    private void EnableArrowBindings()
    {
        _gameInput.NotDisable.Btn_LeftArrow.performed += OnLeftPerformed;
        _gameInput.NotDisable.Btn_LeftArrow.canceled += OnLeftCanceled;

        _gameInput.NotDisable.Btn_RightArrow.performed += OnRightPerformed;
        _gameInput.NotDisable.Btn_RightArrow.canceled += OnRightCanceled;

        _gameInput.NotDisable.Btn_UpArrow.performed += OnUpPerformed;
        _gameInput.NotDisable.Btn_UpArrow.canceled += OnUpCanceled;

        _gameInput.NotDisable.Btn_DownArrow.performed += OnDownPerformed;
        _gameInput.NotDisable.Btn_DownArrow.canceled += OnDownCanceled;
    }

    private void DisableArrowBindings()
    {
        _gameInput.NotDisable.Btn_LeftArrow.performed -= OnLeftPerformed;
        _gameInput.NotDisable.Btn_LeftArrow.canceled -= OnLeftCanceled;

        _gameInput.NotDisable.Btn_RightArrow.performed -= OnRightPerformed;
        _gameInput.NotDisable.Btn_RightArrow.canceled -= OnRightCanceled;

        _gameInput.NotDisable.Btn_UpArrow.performed -= OnUpPerformed;
        _gameInput.NotDisable.Btn_UpArrow.canceled -= OnUpCanceled;

        _gameInput.NotDisable.Btn_DownArrow.performed -= OnDownPerformed;
        _gameInput.NotDisable.Btn_DownArrow.canceled -= OnDownCanceled;
    }

    private void OnLeftPerformed(InputAction.CallbackContext context) => leftArrowUI?.SetPressed(true);
    private void OnLeftCanceled(InputAction.CallbackContext context) => leftArrowUI?.SetPressed(false);

    private void OnRightPerformed(InputAction.CallbackContext context) => rightArrowUI?.SetPressed(true);
    private void OnRightCanceled(InputAction.CallbackContext context) => rightArrowUI?.SetPressed(false);

    private void OnUpPerformed(InputAction.CallbackContext context) => upArrowUI?.SetPressed(true);
    private void OnUpCanceled(InputAction.CallbackContext context) => upArrowUI?.SetPressed(false);

    private void OnDownPerformed(InputAction.CallbackContext context) => downArrowUI?.SetPressed(true);
    private void OnDownCanceled(InputAction.CallbackContext context) => downArrowUI?.SetPressed(false);

    #endregion

    #region 3D Movement Bindings (J, K, L, U, I, O)

    [Header("3D Movement UI References")]
    [SerializeField] private KeyVisual jKeyUI;
    [SerializeField] private KeyVisual kKeyUI;
    [SerializeField] private KeyVisual lKeyUI;
    [SerializeField] private KeyVisual uKeyUI;
    [SerializeField] private KeyVisual iKeyUI;
    [SerializeField] private KeyVisual oKeyUI;

    private void Enable3DMovementBindings()
    {
        _gameInput.NotDisable.Btn_J.performed += OnJPerformed;
        _gameInput.NotDisable.Btn_J.canceled += OnJCanceled;

        _gameInput.NotDisable.Btn_K.performed += OnKPerformed;
        _gameInput.NotDisable.Btn_K.canceled += OnKCanceled;

        _gameInput.NotDisable.Btn_L.performed += OnLPerformed;
        _gameInput.NotDisable.Btn_L.canceled += OnLCanceled;

        _gameInput.NotDisable.Btn_U.performed += OnUPerformed;
        _gameInput.NotDisable.Btn_U.canceled += OnUCanceled;

        _gameInput.NotDisable.Btn_I.performed += OnIPerformed;
        _gameInput.NotDisable.Btn_I.canceled += OnICanceled;

        _gameInput.NotDisable.Btn_O.performed += OnOPerformed;
        _gameInput.NotDisable.Btn_O.canceled += OnOCanceled;
    }

    private void Disable3DMovementBindings()
    {
        _gameInput.NotDisable.Btn_J.performed -= OnJPerformed;
        _gameInput.NotDisable.Btn_J.canceled -= OnJCanceled;

        _gameInput.NotDisable.Btn_K.performed -= OnKPerformed;
        _gameInput.NotDisable.Btn_K.canceled -= OnKCanceled;

        _gameInput.NotDisable.Btn_L.performed -= OnLPerformed;
        _gameInput.NotDisable.Btn_L.canceled -= OnLCanceled;

        _gameInput.NotDisable.Btn_U.performed -= OnUPerformed;
        _gameInput.NotDisable.Btn_U.canceled -= OnUCanceled;

        _gameInput.NotDisable.Btn_I.performed -= OnIPerformed;
        _gameInput.NotDisable.Btn_I.canceled -= OnICanceled;

        _gameInput.NotDisable.Btn_O.performed -= OnOPerformed;
        _gameInput.NotDisable.Btn_O.canceled -= OnOCanceled;
    }

    private void OnJPerformed(InputAction.CallbackContext context) => jKeyUI?.SetPressed(true);
    private void OnJCanceled(InputAction.CallbackContext context) => jKeyUI?.SetPressed(false);

    private void OnKPerformed(InputAction.CallbackContext context) => kKeyUI?.SetPressed(true);
    private void OnKCanceled(InputAction.CallbackContext context) => kKeyUI?.SetPressed(false);

    private void OnLPerformed(InputAction.CallbackContext context) => lKeyUI?.SetPressed(true);
    private void OnLCanceled(InputAction.CallbackContext context) => lKeyUI?.SetPressed(false);

    private void OnUPerformed(InputAction.CallbackContext context) => uKeyUI?.SetPressed(true);
    private void OnUCanceled(InputAction.CallbackContext context) => uKeyUI?.SetPressed(false);

    private void OnIPerformed(InputAction.CallbackContext context) => iKeyUI?.SetPressed(true);
    private void OnICanceled(InputAction.CallbackContext context) => iKeyUI?.SetPressed(false);

    private void OnOPerformed(InputAction.CallbackContext context) => oKeyUI?.SetPressed(true);
    private void OnOCanceled(InputAction.CallbackContext context) => oKeyUI?.SetPressed(false);

    #endregion
}
