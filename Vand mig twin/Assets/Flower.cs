using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Flower : MonoBehaviour
{
    public float timeWithoutWater; // seconds
    public bool isDead = false;

    private const float MaxTimeWithoutWater = 86400f; // 24 hours

    void Update()
    {
        if (isDead) return;

        timeWithoutWater += Time.deltaTime;

        if (timeWithoutWater >= MaxTimeWithoutWater)
        {
            Die();
        }
    }

    public void Water()
    {
        if (isDead) return;

        timeWithoutWater = 0f;
        Debug.Log(gameObject.name + " was watered!");
    }

    void Die()
    {
        isDead = true;
        Debug.Log(gameObject.name + " has died!");

        // Optional: change sprite color to show death
        GetComponent<SpriteRenderer>().color = Color.gray;
    }

    public bool IsThirsty()
    {
        // Example: thirsty after 20 hours
        return timeWithoutWater >= 72000f;
    }
}
