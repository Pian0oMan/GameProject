/***************************************************************
*file: GoToNextLevel.cs
*author: Edwin Diaz
*class: CS 4700 – Game Development
*assignment: Final Program
*date last modified: 12/5/2026
*
*purpose: This script loads the next scene when the player walks into the
*end-of-level trigger.
*
****************************************************************/
using UnityEngine;
using UnityEngine.SceneManagement;

public class GoToNextLevel : MonoBehaviour
{
    private const string PLAYER_TAG = "Player";

    [Header("Scene Name")]
    [SerializeField] private string nextLevelSceneName;

    private bool isPlayerAtEndOfLevel;

    //function: Awake
    //purpose: Unity calls this first; sets the starting values
    private void Awake()
    {
        isPlayerAtEndOfLevel = false;
    }

    //function: OnTriggerEnter2D
    //purpose: Unity calls this when something enters the trigger; if it's the
    //player, loads the next scene (only once)
    private void OnTriggerEnter2D(Collider2D playerCollider)
    {
        if (!isPlayerAtEndOfLevel && playerCollider.CompareTag(PLAYER_TAG))
        {
            isPlayerAtEndOfLevel = true;
            print("Player reached the end of the level. Loading next scene: " + nextLevelSceneName);

            SceneManager.LoadScene(nextLevelSceneName);
        }
    }
}
