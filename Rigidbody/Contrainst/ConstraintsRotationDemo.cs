using UnityEngine;
using UnityEngine.InputSystem;

public class ConstraintsRotationDemo : MonoBehaviour
{
    [SerializeField] private float spinImpulse = 6f;
    [SerializeField] private Vector3 direction = Vector3.right;
    [SerializeField] private Rigidbody cube;

    #region Setup Input Callbacks

    private Rigidbody[] _bars;
    private Vector3[] _startPositions;
    private Quaternion[] _startRotations;
    private MassInput inputActions;

    private void Awake()
    {
        inputActions = new();
        _bars = new[] { cube };
        _startPositions = new Vector3[_bars.Length];
        _startRotations = new Quaternion[_bars.Length];

        for (int i = 0; i < _bars.Length; i++)
        {
            _startPositions[i] = _bars[i].position;
            _startRotations[i] = _bars[i].rotation;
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
        cube.AddTorque(direction * spinImpulse, ForceMode.Impulse);
    }

    #region Reset

    private void ResetDemo(InputAction.CallbackContext _)
    {
        for (int i = 0; i < _bars.Length; i++)
        {
            _bars[i].linearVelocity = Vector3.zero;
            _bars[i].angularVelocity = Vector3.zero;
            _bars[i].position = _startPositions[i];
            _bars[i].rotation = _startRotations[i];
        }
    }

    #endregion
}
