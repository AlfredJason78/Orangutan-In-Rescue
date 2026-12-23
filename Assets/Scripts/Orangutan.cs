using UnityEngine;

// An orangutan waiting to be rescued. Walk into it to save it.
public class Orangutan : MonoBehaviour
{
    bool rescued;

    void OnTriggerEnter2D(Collider2D other)
    {
        if (!rescued && other.GetComponent<PlayerMovement>() != null)
        {
            rescued = true; // so it only counts once
            GameManager.instance.RescueOrangutan();
            Destroy(gameObject);
        }
    }
}
