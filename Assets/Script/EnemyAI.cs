using UnityEngine;

public class EnemyAI : MonoBehaviour
{
    public float detectionRadius = 5f;
    public float moveSpeed = 3f;

    public LayerMask playerLayer;
    public LayerMask wallLayer;

    void Update()
    {
        //Check for Players Layer to be in circle and do following if true
        Collider2D hit = Physics2D.OverlapCircle(transform.position, detectionRadius, playerLayer);

        if (hit != null)
        {
            Vector2 direction = (hit.transform.position - transform.position).normalized;
            float distance = Vector2.Distance(transform.position, hit.transform.position);

            // If there is a wall between player and enemy, stay
            RaycastHit2D wallHit = Physics2D.Raycast(
                transform.position,
                direction,
                distance,
                wallLayer
            );

            if (wallHit.collider == null)
            {
                // If no wall go to player
                transform.position = Vector2.MoveTowards(
                    transform.position,
                    hit.transform.position,
                    moveSpeed * Time.deltaTime
                );
            }
        }
    }

    void OnDrawGizmos()
    {
        Gizmos.DrawWireSphere(transform.position, detectionRadius);

        Gizmos.color = Color.red;
    }
}