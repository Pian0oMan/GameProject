using UnityEngine;

public class Checkpoint : MonoBehaviour
{
    private bool activated;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (!collision.CompareTag("Player"))
            return;

        if (activated)
            return;

        if (GameManager.Instance == null)
        {
            Debug.LogWarning("No GameManager found. Checkpoint could not be activated.");
            return;
        }

        GameManager.Instance.SetCheckpoint(transform);
        activated = true;

        print("Checkpoint activated: " + gameObject.name);
    }
}
