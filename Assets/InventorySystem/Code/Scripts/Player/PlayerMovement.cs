using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    [SerializeField] private float moveSpeed;

    private Rigidbody rb;

    private Vector2 moveDirection;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>(); 
    }

    public void OnMove(InputAction.CallbackContext context)
    {
        moveDirection = context.action.ReadValue<Vector2>();
    }

    private void FixedUpdate()
    {
        rb.linearVelocity = new Vector3(moveDirection.x * moveSpeed, 0, moveDirection.y * moveSpeed);
    }
}
