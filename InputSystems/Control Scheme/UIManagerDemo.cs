using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(PlayerInput))]
public class UIManagerDemo : MonoBehaviour
{
    [SerializeField] private CanvasGroupFader pcUIPanel;
    [SerializeField] private CanvasGroupFader mobileUIPanel;

    private PlayerInput playerInput;

    private void Awake()
    {
        playerInput = GetComponent<PlayerInput>();
    }

    private void OnEnable()
    {
        playerInput.onControlsChanged += OnControlsChange;
    }

    private void OnDisable()
    {
        playerInput.onControlsChanged -= OnControlsChange;
    }

    private void OnControlsChange(PlayerInput input)
    {
        string activeScheme = input.currentControlScheme;
        ApplyUI(activeScheme);
    }

    private void ApplyUI(string scheme)
    {
        if (scheme.Equals("Keyboard&Mouse"))
        {
            mobileUIPanel.Hide();
            pcUIPanel.Show();
        }
        else
        {
            pcUIPanel.Hide();
            mobileUIPanel.Show();
        }
    }
}
