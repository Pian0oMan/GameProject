using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

// Editor-only helper (lives in the Editor folder, never goes into the game build).
//
// Tools > Build Level 2 (new art)
//   1. Copies level1.unity into a NEW scene, level2_new.unity, so it keeps the same
//      Player, HUD, hearts, music, camera, light and level bounds as level 1.
//      (The original level2.unity is not touched.)
//   2. Removes the level 1 ground, platforms, slimes, foreground and backgrounds.
//   3. Adds lvl2Back (slow parallax background) and the level pieces (see below).
//   4. Points level1's end trigger at level2_new and adds level2_new to the build list.
//
// Tools > Rebuild Level 2 Platforms
//   Only deletes and re-creates "Level2Art" in level2_new (use after the art changes).
//   Everything else in the scene (player, boss, exit...) stays as it is.
//
// The level pieces are cut out of lvl2Mid.png into Assets/Sprites/Level2Pieces/
// (one PNG per block/platform). Each piece is its own GameObject with its sprite AND
// its collider, so moving a piece in the Scene view moves both together.
public static class Level2Builder
{
    const string SourceScenePath = "Assets/Scenes/level1.unity";
    const string NewScenePath = "Assets/Scenes/level2_new.unity";
    const string NewSceneName = "level2_new";
    const string BackSpritePath = "Assets/Sprites/lvl2Back.png";
    const string PiecesFolder = "Assets/Sprites/Level2Pieces/";

    // Original art is 1080x1440 px at 100 pixels per unit = 10.8 x 14.4 units, centered on (0,0).
    const float LevelWidth = 10.8f;
    const float LevelHeight = 14.4f;

    // Measured from lvl2Mid.png, in pixels (0,0 = top-left of the image).
    // cut  = the rectangle cut out into the piece's PNG (includes the spikes)
    // body = the solid stone part, which becomes the collider (below the spikes)
    static readonly (string name, RectInt cut, RectInt body)[] Pieces =
    {
        ("UpperBlock", Px(0, 190, 428, 542),    Px(0, 236, 423, 540)),
        ("LowerBlock", Px(0, 652, 428, 1246),   Px(0, 681, 423, 1244)),
        ("Floor",      Px(0, 1285, 1079, 1439), Px(0, 1337, 1079, 1439)),
        // wall collider goes 3 units above the art so you can't jump over it
        ("RightWall",  Px(940, 0, 1079, 1284),  Px(943, -300, 1079, 1336)),
        ("Platform0",  Px(569, 200, 712, 278),  Px(572, 232, 710, 276)),
        ("Platform1",  Px(436, 342, 627, 426),  Px(439, 379, 624, 423)),
        ("Platform2",  Px(610, 479, 753, 557),  Px(613, 511, 751, 555)),
        ("Platform3",  Px(751, 627, 919, 693),  Px(754, 646, 917, 690)),
        ("Platform4",  Px(448, 762, 709, 843),  Px(451, 797, 707, 841)),
        ("Platform5",  Px(681, 938, 901, 1016), Px(684, 969, 899, 1013)),
        ("Platform6",  Px(472, 1069, 644, 1146), Px(474, 1099, 641, 1143)),
        ("Platform7",  Px(649, 1189, 910, 1267), Px(652, 1221, 908, 1265)),
    };

    // Player starts on top of the upper-left block and works their way down the shaft.
    static readonly Vector3 PlayerStart = new Vector3(-4.6f, 5.2f, 0f);
    // Exit: the low tunnel at the bottom-left, under the lower block.
    static readonly Vector3 ExitPosition = new Vector3(-4.9f, -5.7f, 0f);

    [MenuItem("Tools/Build Level 2 (new art)")]
    static void Build()
    {
        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
            return;

        if (AssetDatabase.LoadAssetAtPath<SceneAsset>(NewScenePath) != null &&
            !EditorUtility.DisplayDialog("Build Level 2",
                NewScenePath + " already exists.\nReplace it with a fresh copy of level1?\n\n" +
                "(To only update the platforms, use Tools > Rebuild Level 2 Platforms instead.)",
                "Replace", "Cancel"))
            return;

        Sprite back = PrepareSprite(BackSpritePath);
        if (back == null)
        {
            EditorUtility.DisplayDialog("Build Level 2", "Could not load lvl2Back.png as a sprite.", "OK");
            return;
        }

        AssetDatabase.DeleteAsset(NewScenePath);
        if (!AssetDatabase.CopyAsset(SourceScenePath, NewScenePath))
        {
            EditorUtility.DisplayDialog("Build Level 2", "Could not copy " + SourceScenePath, "OK");
            return;
        }

        Scene scene = EditorSceneManager.OpenScene(NewScenePath, OpenSceneMode.Single);

        // Remember how level 1 sorted its background and ground, so the new art layers the same way
        SpriteRenderer oldBg = FindRoot(scene, "BackgroundGroup")?
            .GetComponentsInChildren<SpriteRenderer>(true).FirstOrDefault(r => r.sprite != null);
        SpriteRenderer oldGround = FindRoot(scene, "Ground")?
            .GetComponentsInChildren<SpriteRenderer>(true).FirstOrDefault(r => r.sprite != null);
        int bgLayer = oldBg ? oldBg.sortingLayerID : 0;
        int bgOrder = oldBg ? oldBg.sortingOrder : -10;
        float bgZ = oldBg ? oldBg.transform.position.z : 0f;
        int groundLayer = oldGround ? oldGround.sortingLayerID : 0;
        int groundOrder = oldGround ? oldGround.sortingOrder : 0;

        // 1. Remove level 1 layout
        foreach (GameObject root in scene.GetRootGameObjects())
        {
            string n = root.name;
            if (n == "Ground" || n == "ForeGround" || n == "Foreground" || n == "BackgroundGroup" ||
                n.StartsWith("PlatformSmall") || n.StartsWith("PlatformBig") || n.StartsWith("SlimeEnemy"))
            {
                Object.DestroyImmediate(root);
            }
        }

        // 2. Background: slow parallax, no looping (it's already bigger than the level)
        GameObject bg = new GameObject("Background");
        bg.transform.position = new Vector3(0f, 0f, bgZ);
        bg.transform.localScale = Vector3.one * 1.2f;
        SpriteRenderer bgSr = bg.AddComponent<SpriteRenderer>();
        bgSr.sprite = back;
        bgSr.sortingLayerID = bgLayer;
        bgSr.sortingOrder = bgOrder;
        ParallaxLayer parallax = bg.AddComponent<ParallaxLayer>();
        parallax.parallaxFactor = 0.5f;
        parallax.loop = false;

        // 3. Level pieces (sprite + collider on each)
        if (!CreateLevelArt(groundLayer, groundOrder))
            return;

        // 4. Level bounds (camera stops at the edges of the art)
        GameObject bounds = FindRoot(scene, "LevelBounds");
        if (bounds != null)
        {
            bounds.transform.position = Vector3.zero;
            bounds.transform.localScale = Vector3.one;
            BoxCollider2D b = bounds.GetComponent<BoxCollider2D>();
            if (b != null)
            {
                b.offset = Vector2.zero;
                b.size = new Vector2(LevelWidth, LevelHeight);
                b.isTrigger = true;
            }
        }

        // Invisible wall on the left edge of the art (the right wall is one of the pieces)
        GameObject wallLeft = FindRoot(scene, "WallLeft");
        if (wallLeft != null)
        {
            wallLeft.transform.position = new Vector3(-LevelWidth / 2f - 0.25f, 0f, 0f);
            wallLeft.transform.localScale = Vector3.one;
            BoxCollider2D w = wallLeft.GetComponent<BoxCollider2D>();
            if (w != null)
            {
                w.offset = Vector2.zero;
                w.size = new Vector2(0.5f, LevelHeight + 6f);
            }
        }

        // 5. Player start + camera start (camera near the player so parallax doesn't jump on frame 1)
        PlayerMovement player = Object.FindObjectsByType<PlayerMovement>(FindObjectsInactive.Include, FindObjectsSortMode.None).FirstOrDefault();
        if (player != null)
            player.transform.position = PlayerStart;

        CameraFollow cam = Object.FindObjectsByType<CameraFollow>(FindObjectsInactive.Include, FindObjectsSortMode.None).FirstOrDefault();
        if (cam != null)
            cam.transform.position = new Vector3(-0.78f, LevelHeight / 2f - 2.6f, cam.transform.position.z);

        // 6. Exit trigger in the bottom-left tunnel -> back to the main menu for now
        GoToNextLevel exit = Object.FindObjectsByType<GoToNextLevel>(FindObjectsInactive.Include, FindObjectsSortMode.None).FirstOrDefault();
        if (exit != null)
        {
            exit.transform.position = ExitPosition;
            BoxCollider2D e = exit.GetComponent<BoxCollider2D>();
            if (e != null)
            {
                e.offset = Vector2.zero;
                e.size = new Vector2(0.6f, 0.8f);
                e.isTrigger = true;
            }
            SetNextScene(exit, "MainMenu");
        }

        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);

        // 7. Add to build list so SceneManager.LoadScene can find it
        var scenes = EditorBuildSettings.scenes.ToList();
        if (!scenes.Any(sc => sc.path == NewScenePath))
        {
            scenes.Add(new EditorBuildSettingsScene(NewScenePath, true));
            EditorBuildSettings.scenes = scenes.ToArray();
        }

        // 8. Level 1's end trigger now leads to the new level 2
        Scene level1 = EditorSceneManager.OpenScene(SourceScenePath, OpenSceneMode.Single);
        foreach (GoToNextLevel t in Object.FindObjectsByType<GoToNextLevel>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            SetNextScene(t, NewSceneName);
        EditorSceneManager.MarkSceneDirty(level1);
        EditorSceneManager.SaveScene(level1);

        EditorSceneManager.OpenScene(NewScenePath, OpenSceneMode.Single);
        EditorUtility.DisplayDialog("Build Level 2",
            "Created " + NewScenePath + "\n\nlevel1's end trigger now loads " + NewSceneName +
            ".\nThe original level2 scene was not changed.", "OK");
    }

    [MenuItem("Tools/Rebuild Level 2 Platforms")]
    static void RebuildPlatforms()
    {
        if (AssetDatabase.LoadAssetAtPath<SceneAsset>(NewScenePath) == null)
        {
            EditorUtility.DisplayDialog("Rebuild Level 2 Platforms",
                NewScenePath + " doesn't exist yet. Run Tools > Build Level 2 (new art) first.", "OK");
            return;
        }
        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
            return;

        Scene scene = EditorSceneManager.OpenScene(NewScenePath, OpenSceneMode.Single);

        // Keep the same sorting as the current level art (if there is one)
        int layer = 0, order = 0;
        GameObject oldArt = FindRoot(scene, "Level2Art");
        if (oldArt != null)
        {
            SpriteRenderer r = oldArt.GetComponentsInChildren<SpriteRenderer>(true).FirstOrDefault()
                               ?? oldArt.GetComponent<SpriteRenderer>();
            if (r != null) { layer = r.sortingLayerID; order = r.sortingOrder; }
            Object.DestroyImmediate(oldArt);
        }

        if (!CreateLevelArt(layer, order))
            return;

        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
        EditorUtility.DisplayDialog("Rebuild Level 2 Platforms",
            "Level2Art rebuilt: each block/platform is now its own object (sprite + collider).", "OK");
    }

    // Creates "Level2Art" with one child per piece: SpriteRenderer + BoxCollider2D on the same object.
    static bool CreateLevelArt(int sortingLayer, int sortingOrder)
    {
        GameObject art = new GameObject("Level2Art");
        art.transform.position = Vector3.zero;

        foreach (var p in Pieces)
        {
            Sprite sprite = PrepareSprite(PiecesFolder + "lvl2_" + p.name + ".png");
            if (sprite == null)
            {
                EditorUtility.DisplayDialog("Level 2", "Missing sprite: " + PiecesFolder + "lvl2_" + p.name + ".png", "OK");
                Object.DestroyImmediate(art);
                return false;
            }

            Vector2 cutCenter = CenterInWorld(p.cut);
            Vector2 bodyCenter = CenterInWorld(p.body);

            GameObject piece = new GameObject(p.name);
            piece.transform.SetParent(art.transform, false);
            piece.transform.localPosition = cutCenter;

            SpriteRenderer sr = piece.AddComponent<SpriteRenderer>();
            sr.sprite = sprite;
            sr.sortingLayerID = sortingLayer;
            sr.sortingOrder = sortingOrder;

            BoxCollider2D col = piece.AddComponent<BoxCollider2D>();
            col.size = new Vector2(p.body.width / 100f, p.body.height / 100f);
            col.offset = bodyCenter - cutCenter;   // collider sits on the stone, under the spikes
        }
        return true;
    }

    // Pixel rectangle from inclusive left/top/right/bottom (top-left origin)
    static RectInt Px(int left, int top, int right, int bottom)
    {
        return new RectInt(left, top, right - left + 1, bottom - top + 1);
    }

    // Center of a pixel rectangle, converted to world units (image centered on 0,0, 100 px per unit)
    static Vector2 CenterInWorld(RectInt r)
    {
        float cx = r.x + r.width / 2f;
        float cy = r.y + r.height / 2f;
        return new Vector2(cx / 100f - LevelWidth / 2f, LevelHeight / 2f - cy / 100f);
    }

    static void SetNextScene(GoToNextLevel trigger, string sceneName)
    {
        SerializedObject so = new SerializedObject(trigger);
        so.FindProperty("nextLevelSceneName").stringValue = sceneName;
        so.ApplyModifiedPropertiesWithoutUndo();
    }

    static GameObject FindRoot(Scene scene, string name)
    {
        return scene.GetRootGameObjects().FirstOrDefault(g => g.name == name);
    }

    // Make sure the image imports as ONE sprite, centered, 100 pixels per unit
    // (the position numbers above assume exactly that).
    static Sprite PrepareSprite(string path)
    {
        AssetDatabase.ImportAsset(path);
        TextureImporter importer = AssetImporter.GetAtPath(path) as TextureImporter;
        if (importer == null)
            return null;

        TextureImporterSettings settings = new TextureImporterSettings();
        importer.ReadTextureSettings(settings);
        settings.spriteMode = (int)SpriteImportMode.Single;
        settings.spriteAlignment = (int)SpriteAlignment.Center;
        settings.spritePivot = new Vector2(0.5f, 0.5f);
        settings.spriteMeshType = SpriteMeshType.FullRect;
        importer.SetTextureSettings(settings);

        importer.textureType = TextureImporterType.Sprite;
        importer.spriteImportMode = SpriteImportMode.Single;
        importer.spritePixelsPerUnit = 100;
        importer.maxTextureSize = 2048;
        importer.SaveAndReimport();

        return AssetDatabase.LoadAssetAtPath<Sprite>(path);
    }
}
