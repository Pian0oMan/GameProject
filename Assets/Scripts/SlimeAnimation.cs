/***************************************************************
*file: SlimeAnimation.cs
*author: Edwin Diaz
*class: CS 4700 – Game Development
*assignment: Final Program
*date last modified: 12/5/2026
*
*purpose: This script plays the slime's left or right animation
*depending on which side the player is on.
*
****************************************************************/
using UnityEngine;

public class SlimeAnimation : MonoBehaviour
{
    private SlimeMovement slimeMovement;
    private Animator anim;
    private string currentAnim;
    private bool facingRight;

    //function: Awake
    //purpose: Unity calls this first; sets the starting values
    private void Awake()
    {
        currentAnim = "";
        facingRight = true;
    }

    //function: Start
    //purpose: finds the movement script and Animator on the slime
    private void Start()
    {
        slimeMovement = GetComponent<SlimeMovement>();
        anim = GetComponent<Animator>();
    }

    //function: Update
    //purpose: plays SlimeRight or SlimeLeft every frame
    private void Update()
    {
        string action;

        if (isFacingRight())
        {
            action = "SlimeRight";
        }
        else
        {
            action = "SlimeLeft";
        }
        playAnim(action);
    }

    //function: isFacingRight
    //purpose: returns true if the slime should face right; remembers the last
    //direction, so it stays the same when the player is straight above/below
    private bool isFacingRight()
    {
        if (slimeMovement.getDirection() > 0) facingRight = true;
        else if (slimeMovement.getDirection() < 0) facingRight = false;
        return facingRight;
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
