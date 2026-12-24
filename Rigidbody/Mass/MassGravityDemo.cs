using UnityEngine;
using UnityEngine.InputSystem;

public class MassGravityDemo : MonoBehaviour
{
    [Header("Vật thể thí nghiệm")]
    [SerializeField] private Rigidbody sphereLight; // Mass = 1
    [SerializeField] private Rigidbody sphereHeavy; // Mass = 100

    [Header("Điều khiển")]
    [SerializeField] private Key resetKey = Key.R;

    private Vector3 _lightStartPos;
    private Vector3 _heavyStartPos;

    private void Awake()
    {
        _lightStartPos = sphereLight.position;
        _heavyStartPos = sphereHeavy.position;
    }

    private void Update()
    {
        var keyboard = Keyboard.current;
        if (keyboard == null) return;

        if (keyboard[resetKey].wasPressedThisFrame)
        {
            ResetDemo();
        }
    }

    private void ResetDemo()
    {
        ResetBody(sphereLight, _lightStartPos);
        ResetBody(sphereHeavy, _heavyStartPos);
    }

    private void ResetBody(Rigidbody rb, Vector3 startPos)
    {
        rb.linearVelocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;
        rb.position = startPos;
        rb.rotation = Quaternion.identity;
    }
}