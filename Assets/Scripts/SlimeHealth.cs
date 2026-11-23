/**************************************
 * file slimeHealth.cs
 * author Joel Rojo and Craig Takahashi
 * class 4700 Game Development
 * Final Program
 * Purpose: This script defines the health 
 * of the slime and how it takes damage 
 * 
 * **************************************/
using UnityEngine;

public class SlimeHealth : MonoBehaviour{
    public int health = 3;
    private bool isDead;
    public void TakeHit(int damage)
    {
        if (isDead)
            return;

        // Subtract damage from slime health
        health -= damage;

        // Prevent health from going below zero
        health = Mathf.Clamp(health, 0, 3);

        print("Slime Health: " + health);

        // Destroy slime when health reaches zero
        if (health <= 0)
        {
            isDead = true;

            print("Slime defeated!");

            Destroy(gameObject);
        }
    }
}
   