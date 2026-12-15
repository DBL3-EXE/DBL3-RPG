using UnityEngine;

public class StairTeleporter : MonoBehaviour
{
    [SerializeField] private int XEXIT;
    [SerializeField] private int YEXit;

    void OnCollisionEnter2D(Collision2D collision)
    {
        collision.transform.Translate(XEXIT, YEXit, 0);
    }
}
