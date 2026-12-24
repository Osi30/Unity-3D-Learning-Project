using UnityEngine;
using UnityEngine.InputSystem;

public class MassInertiaDemo : MonoBehaviour
{
    [SerializeField] private float pushImpulse = 15f;
    [SerializeField] private Rigidbody cubeLight;
    [SerializeField] private Rigidbody cubeHeavy;

    #region Setup Input Callbacks

    private MassInput inputActions;

    private void Awake()
    {
        _lightStartPos = cubeLight.position;
        _heavyStartPos = cubeHeavy.position;
        inputActions = new();
    }

    private void OnEnable()
    {
        inputActions.Enable();
        inputActions.Gameplay.Reset.performed += ResetDemo;
        inputActions.Gameplay.Play.performed += AddForce;
    }

    private void OnDisable()
    {
        inputActions.Gameplay.Reset.performed -= ResetDemo;
        inputActions.Gameplay.Play.performed -= AddForce;
        inputActions.Disable();
    }

    #endregion

    private void AddForce(InputAction.CallbackContext _)
    {
        cubeLight.AddForce(Vector3.forward * pushImpulse, ForceMode.Impulse);
        cubeHeavy.AddForce(Vector3.forward * pushImpulse, ForceMode.Impulse);
    }

    #region Reset

    private Vector3 _lightStartPos;
    private Vector3 _heavyStartPos;

    private void ResetDemo(InputAction.CallbackContext _)
    {
        ResetBody(cubeLight, _lightStartPos);
        ResetBody(cubeHeavy, _heavyStartPos);
    }

    private void ResetBody(Rigidbody rb, Vector3 startPos)
    {
        rb.linearVelocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;
        rb.position = startPos;
        rb.rotation = Quaternion.identity;
    }

    #endregion
}