using TMPro;
using UnityEngine;

public class DeltaTimeComparisonUI : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI txt_divideDelta;

    private Inputs inputActions;

    private void Awake()
    {
        inputActions = new Inputs();
    }

    private void OnEnable()
    {
        inputActions.Enable();
    }

    private void OnDisable()
    {
        inputActions.Disable();
    }

    private void Update()
    {
        Vector2 rawValue = inputActions.Original.Movement.ReadValue<Vector2>();
        Vector2 dividedValue = Time.deltaTime > 0f
            ? rawValue * (1f / Time.deltaTime)
            : Vector2.zero;

        txt_divideDelta.text = $"({dividedValue.x:F2}, {dividedValue.y:F2})";
    }
}