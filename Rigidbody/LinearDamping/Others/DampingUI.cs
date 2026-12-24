using TMPro;
using UnityEngine;

public class DampingUI : MonoBehaviour
{
    [SerializeField]
    private TextMeshProUGUI text;

    [SerializeField]
    private Rigidbody rb;

    private void Update()
    {
        text.text = rb.linearDamping.ToString();
    }
}
