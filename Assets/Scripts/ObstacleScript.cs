using UnityEngine;
using System.Collections;

public class ObstacleScript : MonoBehaviour
{
    public int penalty = 1;

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            PlayerScript player = other.GetComponent<PlayerScript>();
            if (player != null)
            {
                player.AddScore(-penalty);
                StartCoroutine(BlinkObstacle());
            }
        }
    }

    IEnumerator BlinkObstacle()
    {
        Renderer rend = GetComponent<Renderer>();
        if (rend == null) yield break;
        for (int i = 0; i < 3; i++)
        {
            rend.enabled = false;
            yield return new WaitForSeconds(0.1f);
            rend.enabled = true;
            yield return new WaitForSeconds(0.1f);
        }
    }
}