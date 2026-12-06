/***************************************************************
*file: SlimeHealth.cs
*author: Joel Rojo and Craig Takahashi
*class: CS 4700 – Game Development
*assignment: Final Program
*date last modified: 12/5/2026
*
*purpose: This script defines the health of a slime and how it takes
*damage: it flashes white when hit and is destroyed when its health
*reaches zero.
*
****************************************************************/
using System.Collections;
using UnityEngine;

public class SlimeHealth : MonoBehaviour
{
    private const string FLASH_PROPERTY = "_FlashAmount";
    private const float DESTROY_DELAY = 0.1f;

    [SerializeField] private int health = 3;
    [SerializeField] private float flashTime = 0.1f;

    private bool isDead;

    //function: Awake
    //purpose: Unity calls this first; sets the starting values
    private void Awake()
    {
        isDead = false;
    }

    //function: getHealth
    //purpose: returns the slime's current health
    public int getHealth()
    {
        return health;
    }

    //function: takeHit
    //purpose: removes damage from the slime's health, flashes it white, and
    //destroys it when health reaches zero
    public void takeHit(int damage)
    {
        if (isDead)
            return;

        // Subtract damage from slime health (never below zero)
        health -= damage;
        health = Mathf.Max(health, 0);

        print("Slime Health: " + health);
        StartCoroutine(flash());

        // Destroy slime when health reaches zero
        if (health <= 0)
        {
            isDead = true;

            print("Slime defeated!");

            Destroy(gameObject, DESTROY_DELAY);
        }
    }

    //function: flash
    //purpose: turns the slime white for flashTime seconds
    //(needs the SpriteFlash material on the Sprite Renderer)
    private IEnumerator flash()
    {
        SpriteRenderer sr = GetComponent<SpriteRenderer>();
        sr.material.SetFloat(FLASH_PROPERTY, 1f); // turns white
        yield return new WaitForSeconds(flashTime);
        sr.material.SetFloat(FLASH_PROPERTY, 0f); // back to normal
    }
}
