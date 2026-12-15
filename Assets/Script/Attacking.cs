using UnityEngine;
using UnityEngine.InputSystem;

public class Attacking : MonoBehaviour
{
    [SerializeField] private float Range = 2f;
    [SerializeField] private int DMG = 1;

    public void OnLeftClick(InputAction.CallbackContext context)
    {
        RaycastHit2D hit = Physics2D.Raycast(
        transform.position,   // Start position
        Vector2.right,        // Direction
        Range                    // Distance
        );

        if (hit.collider != null)
        {
            Debug.Log("Hit: " + hit.collider.gameObject.name);
        }

        if (context.performed)
        {
            print("Left Click");
        }
    }

    public void OnRightClick(InputAction.CallbackContext context)
    {
        if (context.performed)
        {
            print("Right Click");
        }
    }


    void OnDrawGizmos()
    {
        Gizmos.DrawWireSphere(transform.position, Range);
    }
}