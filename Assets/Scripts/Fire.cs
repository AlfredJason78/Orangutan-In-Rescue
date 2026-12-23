using UnityEngine;

// A block of fire. You can't walk through it, spray it with water to put it out.
public class Fire : MonoBehaviour
{
    public float health = 1f; // seconds of water it takes to put out (blue fires take longer)

    float startHealth;
    Vector3 startSize;

    void Start()
    {
        startHealth = health;
        startSize = transform.localScale;
    }

    public void HitWithWater()
    {
        health -= Time.deltaTime;

        // the fire shrinks the more water it gets
        float percent = Mathf.Max(0, health / startHealth);
        transform.localScale = startSize * (0.4f + 0.6f * percent);

        if (health <= 0)
        {
            GameManager.instance.FirePutOut();
            Destroy(gameObject);
        }
    }
}
