
using UnityEngine;
using UnityEngine.InputSystem;

public class InterpolateDemo : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 10f;
    [SerializeField] private Rigidbody cubeNone;
    [SerializeField] private Rigidbody cubeInterpolate;

    #region Setup Input Callbacks

    private Rigidbody[] _cubes;
    private Vector3[] _startPositions;
    private MassInput inputActions;

    private void Awake()
    {
        inputActions = new();
        _cubes = new[] { cubeNone, cubeInterpolate };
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
        cubeNone.linearVelocity = Vector3.forward * moveSpeed;
        cubeInterpolate.linearVelocity = Vector3.forward * moveSpeed;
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

