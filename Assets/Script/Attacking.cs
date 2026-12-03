using UnityEngine;
using UnityEngine.InputSystem;

public class MouseTracker : MonoBehaviour
{
    void Update()
    {
        // check if there is a mouse connected so no error
        if (Mouse.current != null)
        {
            // x, y | 950, 530 = middle
            Vector2 mousePos = Mouse.current.position.ReadValue();
            Debug.Log($"Mouse Position: {mousePos}");
            
        }
    }
}