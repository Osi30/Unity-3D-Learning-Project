using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

public class InertiaTensorRotationDemo : MonoBehaviour
{
    [SerializeField] private float spinImpulse = 10f;
    [SerializeField] private Vector3 spinDirection = Vector3.up;
    [SerializeField] private Rigidbody cubeCustom01;
    [SerializeField] private Rigidbody cubeCustom02;
    [SerializeField] private TextMeshProUGUI custom01TensorUI;
    [SerializeField] private TextMeshProUGUI custom02TensorUI;

    #region Setup Input Callbacks

    private Rigidbody[] _cubes;
    private Vector3[] _startPositions;
    private MassInput inputActions;

    private void Awake()
    {
        inputActions = new();
        _cubes = new[] { cubeCustom01, cubeCustom02 };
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
        cubeCustom01.AddTorque(spinDirection * spinImpulse, ForceMode.Impulse);
        cubeCustom02.AddTorque(spinDirection * spinImpulse, ForceMode.Impulse);
    }

    private void Update()
    {
        custom01TensorUI.text = $"ITR1: {cubeCustom01.inertiaTensorRotation.eulerAngles}";
        custom02TensorUI.text = $"ITR2: {cubeCustom02.inertiaTensorRotation.eulerAngles}";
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
