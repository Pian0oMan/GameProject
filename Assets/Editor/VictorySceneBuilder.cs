/***************************************************************
*file: VictorySceneBuilder.cs
*author: Aleksandr Andriyan
*class: CS 4700 – Game Development
*assignment: Final Program
*date last modified: 12/5/2026
*
*purpose: Editor-only tool. Menu: Tools > Build Victory Screen. Makes the
*VictoryScene from a copy of the DeathScene (same canvas, font and
*camera): the main menu's background, a big "VICTORY!" title, and a
*blinking "Press any key to continue" that goes to the MainMenu. Adds it
*to the build list and makes the King Slime in the BossRoom go there
*after it is defeated.
*
****************************************************************/
using System.Linq;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public static class VictorySceneBuilder
{
    private const string SOURCE_SCENE_PATH = "Assets/Scenes/DeathScene.unity";
    private const string VICTORY_SCENE_PATH = "Assets/Scenes/VictoryScene.unity";
    private const string VICTORY_SCENE_NAME = "VictoryScene";
    private const string BOSS_ROOM_PATH = "Assets/Scenes/BossRoom.unity";
    private const string MENU_BACKGROUND_PATH = "Assets/Sprites/starterScreen.png";
    private const string NEXT_SCENE = "MainMenu";

    private const string TITLE_TEXT = "VICTORY!";
    private const float TITLE_FONT_SIZE = 56f;
    private const string PROMPT_TEXT = "Press any key to continue";
    private const float PROMPT_FONT_SIZE = 22f;

    //function: build
    //purpose: menu item; creates the VictoryScene and hooks it up
    [MenuItem("Tools/Build Victory Screen")]
    private static void build()
    {
        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
            return;
        if (AssetDatabase.LoadAssetAtPath<SceneAsset>(VICTORY_SCENE_PATH) != null &&
            !EditorUtility.DisplayDialog("Build Victory Screen", VICTORY_SCENE_PATH + " already exists.\nReplace it?", "Replace", "Cancel"))
            return;

        Sprite menuBackground = AssetDatabase.LoadAllAssetsAtPath(MENU_BACKGROUND_PATH).OfType<Sprite>().FirstOrDefault();
        if (menuBackground == null)
        {
            EditorUtility.DisplayDialog("Build Victory Screen", "Could not load " + MENU_BACKGROUND_PATH, "OK");
            return;
        }

        AssetDatabase.DeleteAsset(VICTORY_SCENE_PATH);
        if (!AssetDatabase.CopyAsset(SOURCE_SCENE_PATH, VICTORY_SCENE_PATH))
        {
            EditorUtility.DisplayDialog("Build Victory Screen", "Could not copy " + SOURCE_SCENE_PATH, "OK");
            return;
        }
        Scene scene = EditorSceneManager.OpenScene(VICTORY_SCENE_PATH, OpenSceneMode.Single);

        // 1. Background: the main menu's picture
        foreach (SpriteRenderer sr in Object.FindObjectsByType<SpriteRenderer>(FindObjectsInactive.Include, FindObjectsSortMode.None))
        {
            if (sr.sprite != null && sr.sprite.name.StartsWith("deathScreen"))
            {
                sr.sprite = menuBackground;
                sr.gameObject.name = "victoryScreen";
            }
        }

        // 2. Find the "GAME OVER" text, remove the buttons
        TMP_Text title = Object.FindObjectsByType<TMP_Text>(FindObjectsInactive.Include, FindObjectsSortMode.None)
            .FirstOrDefault(t => t.text.Contains("GAME OVER"));
        foreach (Button button in Object.FindObjectsByType<Button>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            Object.DestroyImmediate(button.gameObject);

        if (title == null)
        {
            EditorUtility.DisplayDialog("Build Victory Screen", "Couldn't find the GAME OVER text in the DeathScene.", "OK");
            return;
        }

        // 3. "VICTORY!" title
        title.gameObject.name = "VictoryText";
        title.text = TITLE_TEXT;
        title.fontSize = TITLE_FONT_SIZE;
        title.rectTransform.sizeDelta = new Vector2(600f, 90f);
        title.rectTransform.anchoredPosition = new Vector2(0f, 110f);

        // 4. "Press any key to continue" (a copy of the title, smaller, near the bottom)
        GameObject promptObj = Object.Instantiate(title.gameObject, title.transform.parent);
        promptObj.name = "PressAnyKeyText";
        TMP_Text prompt = promptObj.GetComponent<TMP_Text>();
        prompt.text = PROMPT_TEXT;
        prompt.fontSize = PROMPT_FONT_SIZE;
        prompt.rectTransform.sizeDelta = new Vector2(600f, 40f);
        prompt.rectTransform.anchoredPosition = new Vector2(0f, -150f);

        // 5. Any key -> main menu
        GameObject controller = new GameObject("VictoryController");
        SerializedObject anyKey = new SerializedObject(controller.AddComponent<AnyKeyToContinue>());
        anyKey.FindProperty("nextSceneName").stringValue = NEXT_SCENE;
        anyKey.FindProperty("blinkingText").objectReferenceValue = prompt;
        anyKey.ApplyModifiedPropertiesWithoutUndo();

        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);

        // 6. Build list, so SceneManager.LoadScene can find it
        var scenes = EditorBuildSettings.scenes.ToList();
        if (!scenes.Any(sc => sc.path == VICTORY_SCENE_PATH))
        {
            scenes.Add(new EditorBuildSettingsScene(VICTORY_SCENE_PATH, true));
            EditorBuildSettings.scenes = scenes.ToArray();
        }

        // 7. The King Slime goes here after it is defeated
        string bossNote = "";
        if (AssetDatabase.LoadAssetAtPath<SceneAsset>(BOSS_ROOM_PATH) != null)
        {
            Scene bossRoom = EditorSceneManager.OpenScene(BOSS_ROOM_PATH, OpenSceneMode.Single);
            BossAttack boss = Object.FindObjectsByType<BossAttack>(FindObjectsInactive.Include, FindObjectsSortMode.None).FirstOrDefault();
            if (boss != null)
            {
                SerializedObject bossSo = new SerializedObject(boss);
                bossSo.FindProperty("sceneAfterDeath").stringValue = VICTORY_SCENE_NAME;
                bossSo.ApplyModifiedPropertiesWithoutUndo();
                EditorSceneManager.MarkSceneDirty(bossRoom);
                EditorSceneManager.SaveScene(bossRoom);
                bossNote = "\nThe King Slime now goes to the VictoryScene when defeated.";
            }
            else
            {
                bossNote = "\nNo boss with BossAttack found in BossRoom - run Tools > Build Boss Room, then this again.";
            }
        }

        EditorSceneManager.OpenScene(VICTORY_SCENE_PATH, OpenSceneMode.Single);
        EditorUtility.DisplayDialog("Build Victory Screen", "Created " + VICTORY_SCENE_PATH + "." + bossNote, "OK");
    }
}
