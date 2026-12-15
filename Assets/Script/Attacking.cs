using UnityEngine;
using UnityEngine.InputSystem;
public class Attacking : MonoBehaviour
{
    [SerializeField] private float Range = 2f;
    [SerializeField] private int DMG = 1;
    [SerializeField] private LayerMask enemyLayer;

    public void OnLeftClick(InputAction.CallbackContext context)
    {
        if (context.performed)
        {
            Collider2D enemy = Physics2D.OverlapCircle(transform.position, Range, enemyLayer);

            if (enemy != null)
            {
                EnemyAI DMGAI = enemy.GetComponent<EnemyAI>();

                DMGAI.TakeDamage(DMG);
                
            }

            // print("Left Click");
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