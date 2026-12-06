/***************************************************************
*file: PlayerAnimation.cs
*author: Edwin Diaz
*class: CS 4700 – Game Development
*assignment: Final Program
*date last modified: 12/5/2026
*
*purpose: This script picks the player's animation every frame: Run or
*Idle on the ground, Jump or Fall in the air, each in a Left or Right
*version depending on the way the player is facing.
*
****************************************************************/
using UnityEngine;

public class PlayerAnimation : MonoBehaviour
{
    private PlayerMovement playerMovement;
    private Animator anim;
    private string currentAnim;

    //function: Awake
    //purpose: Unity calls this first; sets the starting values
    private void Awake()
    {
        currentAnim = "";
    }

    //function: Start
    //purpose: finds the movement script and Animator on the player
    private void Start()
    {
        playerMovement = GetComponent<PlayerMovement>();
        anim = GetComponent<Animator>();
    }

    //function: Update
    //purpose: chooses and plays the right animation every frame
    private void Update()
    {
        string action;

        // Grounded = run or idle, in the air = jump or fall
        if (playerMovement.isGrounded())
        {
            action = (playerMovement.getXAxis() != 0) ? "Run" : "Idle";
        }
        else
        {
            action = (playerMovement.getYVelocity() > 0) ? "Jump" : "Fall";
        }

        // Direction is checked every frame
        string direction = playerMovement.isFacingRight() ? "Right" : "Left";

        playAnim(action + direction);
    }

    //function: playAnim
    //purpose: plays the named animation state, only if it isn't already playing
    private void playAnim(string animName)
    {
        if (animName == currentAnim) return;
        anim.Play(animName);
        currentAnim = animName;
    }
}
