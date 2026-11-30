/**************************************
 * file HeartsUI.cs
 * class 4700 Game Development
 * Final Program
 * Purpose: Shows the player's health as hearts on screen.
 * Each heart = 2 health (full = 2, half = 1, empty = 0).
 * Reads PlayerHealth.currentHealth and swaps the heart sprites.
 * **************************************/
using UnityEngine;
using UnityEngine.UI;

public class HeartsUI : MonoBehaviour
{
    public PlayerHealth playerhealth;
    public Image[] hearts;

    public Sprite fullHeart;
    public Sprite halfHeart;
    public Sprite emptyHeart;

    void Update()
    {
        for (int i = 0; i < hearts.Length; i++)
            {
            
            int heartHealth = playerhealth.currentHealth - (i * 2);
        // this runs once for each heart
        // i is 0, then 1, then 2, then 3, then 4
        
            if (heartHealth >= 2)
                {hearts[i].sprite = fullHeart;}
        
            else if (heartHealth == 1)
                {hearts[i].sprite = halfHeart;}
        
            else 
                {hearts[i].sprite = emptyHeart;}
            }
        
    }
}
