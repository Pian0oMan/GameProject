/***************************************************************
*file: HeartsUI.cs
*author: Aleksandr Andriyan
*class: CS 4700 – Game Development
*assignment: Final Program
*date last modified: 12/5/2026
*
*purpose: This script shows the player's health as hearts on screen.
*Each heart = 2 health (full = 2, half = 1, empty = 0). It reads the
*player's current health every frame and swaps the heart sprites.
*
****************************************************************/
using UnityEngine;
using UnityEngine.Serialization;
using UnityEngine.UI;

public class HeartsUI : MonoBehaviour
{
    private const int HEALTH_PER_HEART = 2;

    [FormerlySerializedAs("playerhealth")]   // keeps the reference set under the old name
    [SerializeField] private PlayerHealth playerHealth;
    [SerializeField] private Image[] hearts;

    [SerializeField] private Sprite fullHeart;
    [SerializeField] private Sprite halfHeart;
    [SerializeField] private Sprite emptyHeart;

    //function: Update
    //purpose: sets every heart to full, half or empty based on the player's health
    private void Update()
    {
        // This runs once for each heart: i is 0, then 1, then 2, then 3, then 4
        for (int i = 0; i < hearts.Length; i++)
        {
            int heartHealth = playerHealth.getCurrentHealth() - (i * HEALTH_PER_HEART);

            if (heartHealth >= HEALTH_PER_HEART)
            {
                hearts[i].sprite = fullHeart;
            }
            else if (heartHealth == 1)
            {
                hearts[i].sprite = halfHeart;
            }
            else
            {
                hearts[i].sprite = emptyHeart;
            }
        }
    }
}
