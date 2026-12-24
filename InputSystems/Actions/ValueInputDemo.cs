using TMPro;
using UnityEngine;

public class ValueInputDemo : MonoBehaviour
{
    [Header("UI Preferences")]
    [SerializeField] private TextMeshProUGUI textUI;
    [SerializeField] private TextMeshProUGUI text2DUI;
    [SerializeField] private TextMeshProUGUI text3DUI;

    [SerializeField] private Input input;
    [SerializeField] private PlayerControls _playerControls;

    private PlayerActionsTest _gameInput;

    private void Start()
    {
        _gameInput = input.InputActions;
    }

    private void Update()
    {
        if (_gameInput == null) return;

        //Collect1DAxisInput();
        //CollectMovementInput();
        CollectSwimInput();
    }

    private void Collect1DAxisInput()
    {
        float value = _gameInput.Gameplay.Glide.ReadValue<float>();
        textUI.text = value.ToString();
        _playerControls.MoveCharacter(new Vector2(value, 0f));
    }

    private void CollectMovementInput()
    {
        Vector2 value = _gameInput.Gameplay.Movement.ReadValue<Vector2>();
        text2DUI.text = value.ToString();
        _playerControls.MoveCharacter(new Vector3(value.x, 0f, value.y));
    }

    private void CollectSwimInput()
    {
        Vector3 value = _gameInput.Gameplay.Swim.ReadValue<Vector3>();
        //text3DUI.text = value.ToString();
        _playerControls.MoveCharacter(new Vector3(value.x, value.z, value.y));
    }
}
