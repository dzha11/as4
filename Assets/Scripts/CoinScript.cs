using UnityEngine;

public class CoinScript : MonoBehaviour
{
    public int value = 1;
    public float rotateSpeed = 90f;

    void Update()
    {
        transform.Rotate(Vector3.up * rotateSpeed * Time.deltaTime);
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            PlayerScript player = other.GetComponent<PlayerScript>();
            if (player != null) player.AddScore(value);
            Destroy(gameObject);
        }
    }
}