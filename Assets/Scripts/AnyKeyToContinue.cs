/***************************************************************
*file: AnyKeyToContinue.cs
*author: Aleksandr Andriyan
*class: CS 4700 – Game Development
*assignment: Final Program
*date last modified: 12/5/2026
*
*purpose: This script is used on the victory screen. It gently blinks the
*"Press any key to continue" text and loads the next scene (the main menu)
*when the player presses any key or mouse button. Key presses only count
*after a short delay, so a button the player was still mashing at the end
*of the boss fight doesn't skip the screen.
*
****************************************************************/
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class AnyKeyToContinue : MonoBehaviour
{
    private const float BLINK_SPEED = 3f;
    private const float MIN_ALPHA = 0.25f;

    [SerializeField] private string nextSceneName = "MainMenu";
    [Tooltip("Seconds before a key press counts")]
    [SerializeField] private float inputDelay = 1f;
    [Tooltip("Optional: the text that blinks")]
    [SerializeField] private TMP_Text blinkingText;

    private float startTime;
    private bool loading;

    //function: Awake
    //purpose: Unity calls this first; sets the starting values
    private void Awake()
    {
        startTime = 0f;
        loading = false;
    }

    //function: Start
    //purpose: remembers when the screen appeared
    private void Start()
    {
        startTime = Time.time;
    }

    //function: Update
    //purpose: blinks the text and loads the next scene on any key press
    private void Update()
    {
        if (blinkingText != null)
        {
            float t = (Mathf.Sin(Time.time * BLINK_SPEED) + 1f) / 2f;   // 0..1
            Color c = blinkingText.color;
            c.a = Mathf.Lerp(MIN_ALPHA, 1f, t);
            blinkingText.color = c;
        }

        if (!loading && Time.time - startTime >= inputDelay && Input.anyKeyDown)
        {
            loading = true;
            SceneManager.LoadScene(nextSceneName);
        }
    }
}
