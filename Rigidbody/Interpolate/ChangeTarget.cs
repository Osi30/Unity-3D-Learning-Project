using TMPro;
using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.InputSystem;

public class ChangeTarget : MonoBehaviour
{
    [SerializeField] private CinemachineCamera camera;
    [SerializeField] private Transform cubeNone;
    [SerializeField] private Transform cubeInterpolate;
    [SerializeField] private TextMeshProUGUI text;

    private Transform currentTarget;
    private MassInput inputActions;

    private void Awake()
    {
        inputActions = new();
        currentTarget = cubeNone;
        camera.Target.TrackingTarget = cubeNone.transform;
        text.text = $"Current: {currentTarget.name}";
    }

    private void Change(InputAction.CallbackContext _)
    {
        if (currentTarget.Equals(cubeNone))
            currentTarget = cubeInterpolate;
        else
            currentTarget = cubeNone;

        camera.Target.TrackingTarget = currentTarget;
        text.text = $"Current: {currentTarget.name}";
    }

    private void OnEnable()
    {
        inputActions.Enable();
        inputActions.Gameplay.ChangeCam.performed += Change;
    }

    private void OnDisable()
    {
        inputActions.Gameplay.ChangeCam.performed -= Change;
        inputActions.Disable();
    }
}
