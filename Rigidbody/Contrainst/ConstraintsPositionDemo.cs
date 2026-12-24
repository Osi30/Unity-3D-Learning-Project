using UnityEngine;
using UnityEngine.InputSystem;

public class ConstraintsPositionDemo : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 5f;
    [SerializeField] private Vector3 direction = Vector3.right;
    [SerializeField] private Rigidbody cubePhysics;

    #region Setup Input Callbacks

    private Rigidbody[] _cubes;
    private Vector3[] _startPositions;
    private MassInput inputActions;
    private bool _isMoving;

    private void Awake()
    {
        inputActions = new();
        _cubes = new[] { cubePhysics };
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
        cubePhysics.AddForce(direction * moveSpeed, ForceMode.VelocityChange);
    }

    #region Reset

    private void ResetDemo(InputAction.CallbackContext _)
    {
        _isMoving = false;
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
