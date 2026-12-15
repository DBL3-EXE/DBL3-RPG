using UnityEngine;

public class EnemyAI : MonoBehaviour
{
    // Variables
    public float detectionRadius = 5f;
    public float moveSpeed = 3f;
    [SerializeField] private int HP = 10;
    // [SerializeField] private int DPA = 1;

    private GameObject Enemy;

    void Start()
    {
        Enemy = this.gameObject;
        print("Gameobject: " + Enemy);
    }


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

    public void TakeDamage(int DMG)
    {
        HP -= DMG;
        if (HP <= 0)
        {
            print("Enemy died");
            Destroy(Enemy);
        }
    }

    void OnDrawGizmos()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, detectionRadius);
    }
}