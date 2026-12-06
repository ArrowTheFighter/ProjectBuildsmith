
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.InputSystem;

public class ScrollRectController : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private ScrollRect scrollRect;
    [SerializeField] private InputActionReference scrollInput;

    [Header("Settings")]
    [SerializeField] private float scrollSpeed = 1f;

    private void OnEnable()
    {
        scrollInput.action.Enable();
    }

    private void OnDisable()
    {
        scrollInput.action.Disable();
    }

    private void Update()
    {
        Vector2 input = scrollInput.action.ReadValue<Vector2>();

        scrollRect.verticalNormalizedPosition +=
            input.y * scrollSpeed * Time.deltaTime;
    }
}
