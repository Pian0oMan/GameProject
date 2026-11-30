/**************************************
 * file slimeHealth.cs
 * author Joel Rojo and Craig Takahashi
 * class 4700 Game Development
 * Final Program
 * Purpose: This script defines the health 
 * of the slime and how it takes damage 
 * 
 * **************************************/
using System.Collections;
using UnityEngine;

public class SlimeHealth : MonoBehaviour{
    public int health = 3;
    private bool isDead;
    public float flashTime = 0.1f;

    IEnumerator Flash()
    {
        SpriteRenderer sr = GetComponent<SpriteRenderer>();
        sr.material.SetFloat("_FlashAmount", 1f); // turns white
        yield return new WaitForSeconds(flashTime);
        sr.material.SetFloat("_FlashAmount", 0f); // back to normal
    }
    public void TakeHit(int damage)
    {
        if (isDead)
            return;

        // Subtract damage from slime health
        health -= damage;

        // Prevent health from going below zero
        health = Mathf.Clamp(health, 0, 3);

        print("Slime Health: " + health);
        StartCoroutine(Flash());

        // Destroy slime when health reaches zero
        if (health <= 0)
        {
            isDead = true;

            print("Slime defeated!");

            Destroy(gameObject, 0.1f);
        }
    }
}
   