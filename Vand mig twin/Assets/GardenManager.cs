using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class GardenManager : MonoBehaviour
{
    public Flower[] flowers;
    public int currentIndex = 0;
    float thirstyTimer = 0f;
    const float WarningDelay = 10f; // 10 seconds


    public TextMeshProUGUI waterWarning;

    void Start()
    {
        SelectFlower(0);
        waterWarning.gameObject.SetActive(false);
    }

    void Update()
    {
        // SPACE = water (Makey Makey middle button)
        if (Input.GetKeyDown(KeyCode.Space))
        {
            flowers[currentIndex].Water();
            waterWarning.gameObject.SetActive(false);
        }

        // A = previous flower
        if (Input.GetKeyDown(KeyCode.A))
        {
            SwitchFlower(-1);
        }

        // D = next flower
        if (Input.GetKeyDown(KeyCode.D))
        {
            SwitchFlower(1);
        }

        // Show thirst warning
        if (flowers[currentIndex].IsThirsty() && !flowers[currentIndex].isDead)
        {
            thirstyTimer += Time.deltaTime;

            if (thirstyTimer >= WarningDelay)
            {
                waterWarning.gameObject.SetActive(true);
            }
        }
        else
        {
            thirstyTimer = 0f;
            waterWarning.gameObject.SetActive(false);
        }

    }

    void SwitchFlower(int direction)
    {
        currentIndex += direction;

        if (currentIndex < 0)
            currentIndex = flowers.Length - 1;
        if (currentIndex >= flowers.Length)
            currentIndex = 0;

        SelectFlower(currentIndex);
    }

    void SelectFlower(int index)
    {
        for (int i = 0; i < flowers.Length; i++)
        {
            SpriteRenderer sr = flowers[i].GetComponent<SpriteRenderer>();

            if (i == index)
            {
                sr.sortingOrder = 10; // foreground
                flowers[i].tag = "CurrentFlower";
            }
            else
            {
                sr.sortingOrder = 0; // background
                flowers[i].tag = "Untagged";
            }
        }
    }
}
