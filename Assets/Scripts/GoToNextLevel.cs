using UnityEngine;

public class GoToNextLevel : MonoBehaviour
{
    private bool isPlayerAtEndOfLevel = false;

    [Header("Scene Name")]
    [SerializeField] private string nextLevelSceneName;
    
    public void OnTriggerEnter2D(Collider2D playerCollider)
    {
        // Load the next scene when player reaches the end of the level
        // By checking if the player collides with the end of level trigger
        if(!isPlayerAtEndOfLevel && playerCollider.CompareTag("Player"))
        {
            isPlayerAtEndOfLevel = true;
            print("Player reached the end of the level. Loading next scene: " + nextLevelSceneName);

            UnityEngine.SceneManagement.SceneManager.LoadScene(nextLevelSceneName);
        }
    }
}
