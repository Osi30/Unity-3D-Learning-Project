using UnityEngine;
using UnityEngine.InputSystem;

public class CoMStableDemo : MonoBehaviour
{
    [SerializeField] private float knockImpulse = 4f;
    [SerializeField] private Rigidbody capsuleAuto;
    [SerializeField] private Rigidbody capsule01;
    [SerializeField] private Rigidbody capsule02;

    #region Setup Input Callbacks

    private Rigidbody[] _capsules;
    private Vector3[] _startPositions;
    private MassInput inputActions;

    private void Awake()
    {
        inputActions = new();
        _capsules = new[] { capsuleAuto, capsule01, capsule02 };
        _startPositions = new Vector3[_capsules.Length];

        for (int i = 0; i < _capsules.Length; i++)
        {
            _startPositions[i] = _capsules[i].position;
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
        // Hit the top of two blocks from the side
        ApplyTopKnock(capsuleAuto);
        ApplyTopKnock(capsule01);
    }

    private void ApplyTopKnock(Rigidbody rb)
    {
        Vector3 topPoint = rb.position + Vector3.up * 1.2f;
        rb.AddForceAtPosition(Vector3.right * knockImpulse, topPoint, ForceMode.Impulse);
    }

    #region Reset & Gizmos

    private void ResetDemo(InputAction.CallbackContext _)
    {
        for (int i = 0; i < _capsules.Length; i++)
        {
            _capsules[i].linearVelocity = Vector3.zero;
            _capsules[i].angularVelocity = Vector3.zero;
            _capsules[i].position = _startPositions[i];
            _capsules[i].rotation = Quaternion.identity;
        }
    }

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.white;
        if (capsuleAuto != null) Gizmos.DrawSphere(capsuleAuto.worldCenterOfMass, 0.15f);
        if (capsule01 != null) Gizmos.DrawSphere(capsule01.worldCenterOfMass, 0.15f);
        if (capsule02 != null) Gizmos.DrawSphere(capsule02.worldCenterOfMass, 0.15f);
    }

    #endregion
}
