/***************************************************************
*file: SceneChanger.cs
*author: Edwin Diaz
*class: CS 4700 – Game Development
*assignment: Final Program
*date last modified: 12/5/2026
*
*purpose: This script lets UI buttons (main menu, death screen) load a
*scene by name.
*
****************************************************************/
using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneChanger : MonoBehaviour
{
    //function: changeScene
    //purpose: loads the scene with the given name (called by a button's On Click)
    public void changeScene(string sceneName)
    {
        SceneManager.LoadScene(sceneName);
    }
}
