using UnityEngine;

// Put this on spikes (and the area under the map). Touching it sends you back to the last fire truck.
public class DeathZone : MonoBehaviour
{
    void OnTriggerEnter2D(Collider2D other)
    {
        PlayerMovement player = other.GetComponent<PlayerMovement>();
        if (player != null)
        {
            player.Die();
        }
    }
}
