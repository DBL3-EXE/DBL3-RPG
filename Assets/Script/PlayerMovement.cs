using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{

    private Vector2 MoveInput;
    

    public float moveSpeed = 13f;

    private Rigidbody2D rb;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    public void OnMove(InputAction.CallbackContext context)
    {
        MoveInput = context.ReadValue<Vector2>();
    }

    

    private void FixedUpdate()
    {
        
        rb.linearVelocity = MoveInput * moveSpeed;
    }

}
