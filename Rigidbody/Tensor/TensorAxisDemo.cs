using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

public class TensorAxisDemo : MonoBehaviour
{
    [SerializeField] private float spinImpulse = 10f;
    [SerializeField] private Vector3 spinDirection = Vector3.up;
    [SerializeField] private Rigidbody cubeAuto;
    [SerializeField] private Rigidbody cubeCustom;
    [SerializeField] private TextMeshProUGUI autoTensorUI;
    [SerializeField] private TextMeshProUGUI customTensorUI;

    #region Setup Input Callbacks

    private Rigidbody[] _cubes;
    private Vector3[] _startPositions;
    private MassInput inputActions;

    private void Awake()
    {
        inputActions = new();
        _cubes = new[] { cubeAuto, cubeCustom };
        _startPositions = new Vector3[_cubes.Length];

        for (int i = 0; i < _cubes.Length; i++)
        {
            _startPositions[i] = _cubes[i].position;
        }
    }

    private void OnEnable()
    {
        inputActions.Enable();
        inputActions.Gameplay.Reset.performed += ResetDemo;
        inputActions.Gameplay.Play.performed += Launch;
    }

    private void OnDisable()
    {
        inputActions.Gameplay.Reset.performed -= ResetDemo;
        inputActions.Gameplay.Play.performed -= Launch;
        inputActions.Disable();
    }

    #endregion

    private void Launch(InputAction.CallbackContext _)
    {
        cubeAuto.AddTorque(spinDirection * spinImpulse, ForceMode.Impulse);
        cubeCustom.AddTorque(spinDirection * spinImpulse, ForceMode.Impulse);
    }

    private void Update()
    {
        autoTensorUI.text = $"Auto: {cubeAuto.inertiaTensor}";
        customTensorUI.text = $"IT: {cubeCustom.inertiaTensor}";
    }

    #region Reset

    private void ResetDemo(InputAction.CallbackContext _)
    {
        for (int i = 0; i < _cubes.Length; i++)
        {
            _cubes[i].linearVelocity = Vector3.zero;
            _cubes[i].angularVelocity = Vector3.zero;
            _cubes[i].position = _startPositions[i];
            _cubes[i].rotation = Quaternion.identity;
        }
    }

    #endregion
}
