using UnityEngine;

public class PlayerAnimation : MonoBehaviour
{
    private PlayerMovement playerMovement;
    private Animator anim;

    private string currentAnim = "";

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public void Start()
    {
        playerMovement = GetComponent<PlayerMovement>();
        anim = GetComponent<Animator>();
    }

    // Update is called once per frame
    public void Update()
    {
        string action;

        //Checks to see if the player is grounded,
        //if yes = animation is either run or idle
        //if no = animation is either jump or fall
        if (playerMovement.IsGrounded())
        {
            action = (playerMovement.GetXAxis() != 0) ? "Run" : "Idle";
        }
        else
        {
            action = (playerMovement.GetYVelocity() > 0) ? "Jump" : "Fall";
        }
        //direction is always checked by default every update
        string direction = playerMovement.IsFacingRight() ? "Right" : "Left";
        print("Action: " + action + " Direction: " + direction);
        PlayAnim(action + direction);
    }

    public void PlayAnim(string animName)
    {
        if (animName == currentAnim) return;
        anim.Play(animName);
        currentAnim = animName;
    }
}
