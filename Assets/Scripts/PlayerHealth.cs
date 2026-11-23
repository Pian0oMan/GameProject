/**************************************
 * file PlayerHealth.cs
 * author Joel Rojo and Craig Takahashi
 * class 4700 Game Development
 * Final Program
 * Purpose: This script allows the player character to take damage
 * 
 * **************************************/
using UnityEngine;

public class PlayerHealth : MonoBehaviour
{
    public int maxHealth = 10;
    public int currentHealth;
    private void Start(){
        currentHealth = maxHealth;
        print("Player Health: 5 Hearts");
    }

    public void HitByEnemy(){
        // Remove half a heart
        currentHealth -= 1;
        currentHealth = Mathf.Clamp(currentHealth, 0, maxHealth);
        print("Player Health: " + currentHealth);

        if (currentHealth <= 0){
            Die();
        }
    }

    private void Die(){
        print("Player has died!");
    }
}
