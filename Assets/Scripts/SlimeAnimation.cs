using UnityEngine;

public class SlimeAnimation : MonoBehaviour
{

    private SlimeMovement slimeMovement;
    private Animator anim;

    private string currentAnim = "";

    private bool facingRight = true;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        slimeMovement = GetComponent<SlimeMovement>();
        anim = GetComponent<Animator>();
    }

    // Update is called once per frame
    void Update()
    {
        string action;

        if (IsFacingRight())
        {
            action = "slimeRight";
        }
        else
        {
            action = "slimeLeft";
        }
        //print(action);
        PlayAnim(action);
    }

    public bool IsFacingRight()
    {
        // Remember which way we're facing (stays the same when you stop)
        if (slimeMovement.GetDirection() > 0) facingRight = true;
        else if (slimeMovement.GetDirection() < 0) facingRight = false;
        return facingRight;
    }

    public void PlayAnim(string animName)
    {
        if (animName == currentAnim) return;
        anim.Play(animName);
        currentAnim = animName;
    }
}
