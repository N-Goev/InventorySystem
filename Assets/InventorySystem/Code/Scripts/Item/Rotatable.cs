using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class Rotatable : MonoBehaviour
{
    [Tooltip("Example: Left Button [Mouse]")]
    [SerializeField] private InputAction pressAction;
    [Tooltip("Example: Delta [Mouse]")]
    [SerializeField] private InputAction axisAction;

    private float rotationSpeed = 100f;

    private Vector2 rotation;

    private bool rotateAllowed = false;

    private void OnEnable()
    {
        pressAction.Enable();
        axisAction.Enable();

        pressAction.performed += OnPressActionPerformed;
        pressAction.canceled += OnPressActionCanceled;

        axisAction.performed += OnAxisActionPerformed;
        axisAction.canceled += OnAxisActionCancelled;
    }

    private void OnDisable()
    {
        pressAction.Disable();
        axisAction.Disable();

        pressAction.performed -= OnPressActionPerformed;
        pressAction.canceled -= OnPressActionCanceled;

        axisAction.performed -= OnAxisActionPerformed;
        axisAction.canceled -= OnAxisActionCancelled;

        StopAllCoroutines();
        rotateAllowed = false;
    }


    private void OnPressActionPerformed(InputAction.CallbackContext context)
    {
        rotateAllowed = true;
        //StartCoroutine(Rotate());
    }


    private void Update()
    {
        if (!rotateAllowed) { return; }

        //Rotate around object Y axis
        transform.Rotate(Vector3.up, -rotation.x * rotationSpeed * Time.unscaledDeltaTime, Space.World);

        //Rotate around object X axis
        transform.Rotate(Camera.main.transform.right, rotation.y * rotationSpeed * Time.unscaledDeltaTime, Space.World);
    }

    private IEnumerator Rotate()
    {
        rotateAllowed = true;

        while (rotateAllowed)
        {
            //Rotate around object Y axis
            transform.Rotate(Vector3.up, -rotation.x, Space.World);

            //Rotate around object X axis
            transform.Rotate(Camera.main.transform.right, rotation.y, Space.World);

            yield return null;
        }
    }

    private void OnPressActionCanceled(InputAction.CallbackContext context)
    {
        rotateAllowed = false;
        rotation = Vector2.zero;
    }

    private void OnAxisActionPerformed(InputAction.CallbackContext context)
    {
        rotation = context.ReadValue<Vector2>();
    }

    private void OnAxisActionCancelled(InputAction.CallbackContext context)
    {
        rotation = Vector2.zero;
    }
}
