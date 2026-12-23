using UnityEngine;
using UnityEngine.Rendering.Universal;

// Put this on a Fire Truck. Touching it saves your spot, and you come back here when you die.
public class Checkpoint : MonoBehaviour
{
    public Transform spawnPoint;
    public Light2D sirenLight;

    bool isOn;

    void Update()
    {
        if (!isOn) return;

        // flash red and blue like a real fire truck
        bool red = Mathf.Repeat(Time.time * 2f, 1f) < 0.5f;
        sirenLight.color = red ? new Color(1f, 0.2f, 0.2f) : new Color(0.25f, 0.45f, 1f);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.GetComponent<PlayerMovement>() != null)
        {
            GameManager.instance.SetCheckpoint(this);
        }
    }

    public void TurnOn()
    {
        isOn = true;
        sirenLight.enabled = true;
    }

    public void TurnOff()
    {
        isOn = false;
        sirenLight.enabled = false;
    }
}
