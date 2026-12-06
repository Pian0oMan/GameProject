/***************************************************************
*file: BossRoomBuilder.cs
*author: Aleksandr Andriyan
*class: CS 4700 – Game Development
*assignment: Final Program
*date last modified: 12/5/2026
*
*purpose: Editor-only tool. Menu: Tools > Build Boss Room. Makes the
*BossRoom scene, a one-screen arena built only from existing art: it
*copies level2_new (same Player, HUD, music, camera, background), builds a
*floor + right wall from the level 2 pieces (left wall = right wall
*mirrored), adds two ledges to escape the boss, and places the King Slime
*in the middle. 3 seconds after the boss dies the game goes to the
*VictoryScene (made by Tools > Build Victory Screen).
*level2_new's exit now leads here, and BossRoom is added to the build list.
*
****************************************************************/
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

public static class BossRoomBuilder
{
    private const string SOURCE_SCENE_PATH = "Assets/Scenes/level2_new.unity";
    private const string SOURCE_SCENE_NAME = "level2_new";
    private const string ROOM_SCENE_PATH = "Assets/Scenes/BossRoom.unity";
    private const string ROOM_SCENE_NAME = "BossRoom";
    private const string SCENE_AFTER_BOSS = "VictoryScene";   // made by Tools > Build Victory Screen

    private const float ROOM_WIDTH = 10.8f;
    private const float SCREEN_HEIGHT = 5.2f;      // camera orthographic size 2.6 * 2
    private const float FLOOR_TOP = -1.6f;         // y of the surface you stand on
    private const float LEDGE_HEIGHT = 1.1f;       // easy to jump onto (jump is ~1.43), but too low to jump over a shockwave underneath
    private const float LEFT_WALL_DROP = 0.6f;     // mirrored wall goes a bit lower so it meets the floor art
    private const float PLAYER_START_X = 3.41f;    // right side; the player starts facing left
    private const float BOSS_START_X = -1.2f;      // left of centre, facing the player
    private const float BOSS_SCENE_DELAY = 3f;
    private const float BOSS_WAKE_UP_RANGE = 8f;

    //function: build
    //purpose: menu item; creates the BossRoom scene with the King Slime
    [MenuItem("Tools/Build Boss Room")]
    private static void build()
    {
        if (AssetDatabase.LoadAssetAtPath<SceneAsset>(SOURCE_SCENE_PATH) == null)
        {
            EditorUtility.DisplayDialog("Build Boss Room", SOURCE_SCENE_PATH + " doesn't exist. Run Tools > Build Level 2 (new art) first.", "OK");
            return;
        }
        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
            return;
        if (AssetDatabase.LoadAssetAtPath<SceneAsset>(ROOM_SCENE_PATH) != null &&
            !EditorUtility.DisplayDialog("Build Boss Room", ROOM_SCENE_PATH + " already exists.\nReplace it?", "Replace", "Cancel"))
            return;

        GameObject bossPrefab = KingSlimeBuilder.createPrefab();
        if (bossPrefab == null)
            return;

        AssetDatabase.DeleteAsset(ROOM_SCENE_PATH);
        if (!AssetDatabase.CopyAsset(SOURCE_SCENE_PATH, ROOM_SCENE_PATH))
        {
            EditorUtility.DisplayDialog("Build Boss Room", "Could not copy " + SOURCE_SCENE_PATH, "OK");
            return;
        }
        Scene scene = EditorSceneManager.OpenScene(ROOM_SCENE_PATH, OpenSceneMode.Single);

        // Same sorting as the level 2 art
        int layer = 0, order = 0;
        GameObject oldArt = Level2Builder.findRoot(scene, "Level2Art");
        SpriteRenderer oldSr = oldArt ? oldArt.GetComponentsInChildren<SpriteRenderer>(true).FirstOrDefault(r => r.sprite != null) : null;
        if (oldSr != null) { layer = oldSr.sortingLayerID; order = oldSr.sortingOrder; }

        // 1. Remove the level 2 layout, enemies and exit (the boss sends you on instead)
        foreach (GameObject root in scene.GetRootGameObjects())
        {
            string n = root.name;
            if (n == "Level2Art" || n == "KingSlime" || n.StartsWith("SlimeEnemy"))
                Object.DestroyImmediate(root);
        }
        foreach (GoToNextLevel exit in Object.FindObjectsByType<GoToNextLevel>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            Object.DestroyImmediate(exit.gameObject);

        // 2. Arena from the level 2 pieces
        GameObject art = new GameObject("BossRoomArt");
        Transform t = art.transform;

        Level2Builder.createPiece("Floor", t, 0f, FLOOR_TOP, false, layer, order);

        Vector2 wall = Level2Builder.bodySize("RightWall");
        float wallX = ROOM_WIDTH / 2f - wall.x / 2f;   // same spot as in level 2 (lines up with the floor art)
        Level2Builder.createPiece("RightWall", t, wallX, FLOOR_TOP + wall.y, false, layer, order);
        GameObject leftWall = Level2Builder.createPiece("RightWall", t, -wallX, FLOOR_TOP + wall.y - LEFT_WALL_DROP, true, layer, order);
        if (leftWall != null) leftWall.name = "LeftWall";

        float innerEdge = wallX - wall.x / 2f;   // where the walls' stone starts
        float ledgeY = FLOOR_TOP + LEDGE_HEIGHT;
        GameObject ledgeL = Level2Builder.createPiece("Platform2", t,
            -innerEdge + Level2Builder.bodySize("Platform2").x / 2f, ledgeY, false, layer, order);
        if (ledgeL != null) ledgeL.name = "LedgeLeft";
        GameObject ledgeR = Level2Builder.createPiece("Platform0", t,
            innerEdge - Level2Builder.bodySize("Platform0").x / 2f, ledgeY, true, layer, order);
        if (ledgeR != null) ledgeR.name = "LedgeRight";

        // 3. Camera bounds = exactly one screen tall, so the camera only pans a little sideways
        float floorBottom = FLOOR_TOP - Level2Builder.bodySize("Floor").y;
        float roomCenterY = floorBottom + SCREEN_HEIGHT / 2f;
        GameObject bounds = Level2Builder.findRoot(scene, "LevelBounds");
        if (bounds != null)
        {
            bounds.transform.position = new Vector3(0f, roomCenterY, 0f);
            BoxCollider2D b = bounds.GetComponent<BoxCollider2D>();
            if (b != null) { b.offset = Vector2.zero; b.size = new Vector2(ROOM_WIDTH, SCREEN_HEIGHT); }
        }

        // 4. Player on the right, facing left toward the boss; camera next to them
        PlayerMovement player = Object.FindObjectsByType<PlayerMovement>(FindObjectsInactive.Include, FindObjectsSortMode.None).FirstOrDefault();
        if (player != null)
        {
            player.transform.position = new Vector3(PLAYER_START_X, FLOOR_TOP + 0.4f, 0f);
            SerializedObject playerSo = new SerializedObject(player);
            playerSo.FindProperty("startFacingRight").boolValue = false;
            playerSo.ApplyModifiedPropertiesWithoutUndo();
        }

        CameraFollow cam = Object.FindObjectsByType<CameraFollow>(FindObjectsInactive.Include, FindObjectsSortMode.None).FirstOrDefault();
        if (cam != null)
            cam.transform.position = new Vector3(0.78f, roomCenterY, cam.transform.position.z);

        // 5. The boss, left of centre (clear of the left ledge)
        GameObject boss = (GameObject)PrefabUtility.InstantiatePrefab(bossPrefab, scene);
        boss.transform.position = new Vector3(BOSS_START_X, FLOOR_TOP + 0.05f, 0f);
        SerializedObject bossMovement = new SerializedObject(boss.GetComponent<BossMovement>());
        bossMovement.FindProperty("player").objectReferenceValue = player != null ? player.transform : null;
        bossMovement.ApplyModifiedPropertiesWithoutUndo();

        SerializedObject bossAttack = new SerializedObject(boss.GetComponent<BossAttack>());
        bossAttack.FindProperty("unlockOnDeath").objectReferenceValue = null;
        bossAttack.FindProperty("sceneAfterDeath").stringValue = SCENE_AFTER_BOSS;
        bossAttack.FindProperty("sceneDelay").floatValue = BOSS_SCENE_DELAY;
        bossAttack.FindProperty("activationRange").floatValue = BOSS_WAKE_UP_RANGE;
        bossAttack.ApplyModifiedPropertiesWithoutUndo();

        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);

        // 6. Build list + level 2's exit leads here
        var scenes = EditorBuildSettings.scenes.ToList();
        if (!scenes.Any(sc => sc.path == ROOM_SCENE_PATH))
        {
            scenes.Add(new EditorBuildSettingsScene(ROOM_SCENE_PATH, true));
            EditorBuildSettings.scenes = scenes.ToArray();
        }

        Scene level2 = EditorSceneManager.OpenScene(SOURCE_SCENE_PATH, OpenSceneMode.Single);
        foreach (GoToNextLevel exit in Object.FindObjectsByType<GoToNextLevel>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            Level2Builder.setNextScene(exit, ROOM_SCENE_NAME);
        EditorSceneManager.MarkSceneDirty(level2);
        EditorSceneManager.SaveScene(level2);

        EditorSceneManager.OpenScene(ROOM_SCENE_PATH, OpenSceneMode.Single);
        Selection.activeGameObject = GameObject.Find("KingSlime");
        EditorUtility.DisplayDialog("Build Boss Room",
            "Created " + ROOM_SCENE_PATH + " with the King Slime.\n\n" +
            SOURCE_SCENE_NAME + "'s exit now leads to " + ROOM_SCENE_NAME +
            ".\nBeating the boss goes to " + SCENE_AFTER_BOSS + " after " + BOSS_SCENE_DELAY + " seconds.", "OK");
    }
}
