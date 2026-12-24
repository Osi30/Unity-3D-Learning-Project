using UnityEngine;
using UnityEngine.InputSystem;

public class InputDemo : MonoBehaviour
{
    [SerializeField] private Input input;
    [SerializeField] private UISlideAndFade fireUI;
    [SerializeField] private UISlideAndFade punchUI;

    private PlayerActionsTest _gameInput;

    private void Start()
    {
        _gameInput = input.InputActions;
        _gameInput.Gameplay.Fire.performed += OnFire;
        _gameInput.Gameplay.Punch.performed += OnPunch;
    }

    private void OnDisable()
    {
        _gameInput.Gameplay.Punch.performed -= OnPunch;
        _gameInput.Gameplay.Fire.performed -= OnFire;
    }

    private void OnFire(InputAction.CallbackContext _) => fireUI.TriggerMotion();

    private void OnPunch(InputAction.CallbackContext _) => punchUI.TriggerMotion();
}
