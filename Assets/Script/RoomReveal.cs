using UnityEngine;
using UnityEngine.Rendering;

public class RoomReveal : MonoBehaviour
{

    [SerializeField] private Collider2D col;
    [SerializeField] private SpriteRenderer sr;

    private int playerCount = 0;

    void Start()
    {
        sr = GetComponent<SpriteRenderer>();
        col = GetComponent<Collider2D>();
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            playerCount++;
            col.enabled = false;
            sr.enabled = false;
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            playerCount--;

            if (playerCount <= 0)
            {
                playerCount = 0;
                col.enabled = true;
                sr.enabled = true;
            }
        }
    }

}
