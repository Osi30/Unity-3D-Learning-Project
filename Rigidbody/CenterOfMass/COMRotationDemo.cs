using UnityEngine;
using UnityEngine.InputSystem;

public class COMRotationDemo : MonoBehaviour
{
    [SerializeField] private float spinImpulse = 6f;
    [SerializeField] private Rigidbody barDefault;
    [SerializeField] private Rigidbody barShifted;

    #region Setup Input Callbacks

    private Rigidbody[] _bars;
    private Vector3[] _startPositions;
    private MassInput inputActions;

    private void Awake()
    {
        inputActions = new();
        _bars = new[] { barDefault, barShifted };
        _startPositions = new Vector3[_bars.Length];

        for (int i = 0; i < _bars.Length; i++)
        {
            _startPositions[i] = _bars[i].position;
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
        barDefault.AddTorque(Vector3.up * spinImpulse, ForceMode.Impulse);
        barShifted.AddTorque(Vector3.up * spinImpulse, ForceMode.Impulse);
    }

    #region Reset

    private void ResetDemo(InputAction.CallbackContext _)
    {
        for (int i = 0; i < _bars.Length; i++)
        {
            _bars[i].linearVelocity = Vector3.zero;
            _bars[i].angularVelocity = Vector3.zero;
            _bars[i].position = _startPositions[i];
            _bars[i].rotation = Quaternion.identity;
        }
    }

    #endregion

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.yellow;
        if (barDefault != null) Gizmos.DrawSphere(barDefault.worldCenterOfMass, 0.15f);
        if (barShifted != null) Gizmos.DrawSphere(barShifted.worldCenterOfMass, 0.15f);
    }
}
