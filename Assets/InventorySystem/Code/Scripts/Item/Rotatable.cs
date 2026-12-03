using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class Rotatable : MonoBehaviour
{
    [Tooltip("Example: Left Button [Mouse]")]
    [SerializeField] private InputAction pressAction;
    [Tooltip("Example: Delta [Mouse]")]
    [SerializeField] private InputAction axisAction;

    [SerializeField] private float rotationSpeed = 1;

    [SerializeField] private float distanceFromCamera = 1.5f;
    private Vector2 rotation;

    private bool rotateAllowed = false;

    private void OnEnable()
    {
        pressAction.Enable();
        axisAction.Enable();

        pressAction.performed += OnPressActionPerformed;
        pressAction.canceled += OnPressActionCanceled;

        axisAction.performed += OnAxisActionPerformed;
    }

    private void OnDisable()
    {
        pressAction.Disable();
        axisAction.Disable();

        pressAction.performed -= OnPressActionPerformed;
        pressAction.canceled -= OnPressActionCanceled;

        axisAction.performed -= OnAxisActionPerformed;

        StopAllCoroutines();
        rotateAllowed = false;
    }

    private IEnumerator Rotate()
    {
        rotateAllowed = true;

        while (rotateAllowed) {
            rotation *= rotationSpeed;
            transform.Rotate(Vector3.up, rotation.x, Space.World);
            transform.Rotate(-Camera.main.transform.right, rotation.y, Space.World);

            yield return null;
        }
    }

    private void OnPressActionPerformed(InputAction.CallbackContext context)
    {
        StartCoroutine(Rotate());
    }

    private void OnPressActionCanceled(InputAction.CallbackContext context)
    {
        rotateAllowed = false;
    }

    private void OnAxisActionPerformed(InputAction.CallbackContext context)
    {
        rotation = context.ReadValue<Vector2>();
    }
}
