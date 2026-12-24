using UnityEngine;
using UnityEngine.InputSystem;

public class LinearDampingSlideDemo : MonoBehaviour
{
    [SerializeField] private float initialSpeed = 12f;
    [SerializeField] private Rigidbody cubeZero;
    [SerializeField] private Rigidbody cubeMedium;
    [SerializeField] private Rigidbody cubeHigh;

    #region Setup Input Callbacks

    private Rigidbody[] _cubes;
    private Vector3[] _startPositions;
    private MassInput inputActions;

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
        cubeZero.linearVelocity = Vector3.forward * initialSpeed;
        cubeMedium.linearVelocity = Vector3.forward * initialSpeed;
        cubeHigh.linearVelocity = Vector3.forward * initialSpeed;
    }

    #region Reset

    private void Awake()
    {
        inputActions = new();
        _cubes = new[] { cubeZero, cubeMedium, cubeHigh };
        _startPositions = new Vector3[_cubes.Length];

        for (int i = 0; i < _cubes.Length; i++)
        {
            _startPositions[i] = _cubes[i].position;
        }
    }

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