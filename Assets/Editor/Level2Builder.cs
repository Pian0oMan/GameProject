/***************************************************************
*file: Level2Builder.cs
*author: Aleksandr Andriyan
*class: CS 4700 – Game Development
*assignment: Final Program
*date last modified: 12/5/2026
*
*purpose: Editor-only tool (lives in the Editor folder, never goes into the
*game build). Adds two menu items:
*  Tools > Build Level 2 (new art): copies level1 into a NEW scene,
*    level2_new, keeping the same Player, HUD, music, camera and bounds;
*    removes the level 1 layout; adds the lvl2Back parallax background and
*    the level 2 pieces; points level1's end trigger at level2_new.
*  Tools > Rebuild Level 2 Platforms: only re-creates "Level2Art" in
*    level2_new (use after the art changes).
*The pieces are cut out of lvl2Mid.png into Assets/Sprites/Level2Pieces/;
*each piece is its own object with its sprite AND collider.
*
****************************************************************/
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

public static class Level2Builder
{
    private const string SOURCE_SCENE_PATH = "Assets/Scenes/level1.unity";
    private const string NEW_SCENE_PATH = "Assets/Scenes/level2_new.unity";
    private const string NEW_SCENE_NAME = "level2_new";
    private const string BACK_SPRITE_PATH = "Assets/Sprites/lvl2Back.png";
    internal const string PIECES_FOLDER = "Assets/Sprites/Level2Pieces/";

    // Original art is 1080x1440 px at 100 pixels per unit = 10.8 x 14.4 units, centered on (0,0)
    private const float PIXELS_PER_UNIT = 100f;
    private const float LEVEL_WIDTH = 10.8f;
    private const float LEVEL_HEIGHT = 14.4f;

    // Measured from lvl2Mid.png, in pixels (0,0 = top-left of the image).
    // cut  = the rectangle cut out into the piece's PNG (includes the spikes)
    // body = the solid stone part, which becomes the collider (below the spikes)
    internal static readonly (string name, RectInt cut, RectInt body)[] PIECES =
    {
        ("UpperBlock", px(0, 190, 428, 542),     px(0, 236, 423, 540)),
        ("LowerBlock", px(0, 652, 428, 1246),    px(0, 681, 423, 1244)),
        ("Floor",      px(0, 1285, 1079, 1439),  px(0, 1337, 1079, 1439)),
        // wall collider goes 3 units above the art so you can't jump over it
        ("RightWall",  px(940, 0, 1079, 1284),   px(943, -300, 1079, 1336)),
        ("Platform0",  px(569, 200, 712, 278),   px(572, 232, 710, 276)),
        ("Platform1",  px(436, 342, 627, 426),   px(439, 379, 624, 423)),
        ("Platform2",  px(610, 479, 753, 557),   px(613, 511, 751, 555)),
        ("Platform3",  px(751, 627, 919, 693),   px(754, 646, 917, 690)),
        ("Platform4",  px(448, 762, 709, 843),   px(451, 797, 707, 841)),
        ("Platform5",  px(681, 938, 901, 1016),  px(684, 969, 899, 1013)),
        ("Platform6",  px(472, 1069, 644, 1146), px(474, 1099, 641, 1143)),
        ("Platform7",  px(649, 1189, 910, 1267), px(652, 1221, 908, 1265)),
    };

    // Player starts on top of the upper-left block and works their way down the shaft
    private static readonly Vector3 PLAYER_START = new Vector3(-4.6f, 5.2f, 0f);
    // Exit: the low tunnel at the bottom-left, under the lower block
    private static readonly Vector3 EXIT_POSITION = new Vector3(-4.9f, -5.7f, 0f);

    //function: build
    //purpose: menu item; creates level2_new from level1 with the level 2 art
    [MenuItem("Tools/Build Level 2 (new art)")]
    private static void build()
    {
        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
            return;

        if (AssetDatabase.LoadAssetAtPath<SceneAsset>(NEW_SCENE_PATH) != null &&
            !EditorUtility.DisplayDialog("Build Level 2",
                NEW_SCENE_PATH + " already exists.\nReplace it with a fresh copy of level1?\n\n" +
                "(To only update the platforms, use Tools > Rebuild Level 2 Platforms instead.)",
                "Replace", "Cancel"))
            return;

        Sprite back = prepareSprite(BACK_SPRITE_PATH);
        if (back == null)
        {
            EditorUtility.DisplayDialog("Build Level 2", "Could not load lvl2Back.png as a sprite.", "OK");
            return;
        }

        AssetDatabase.DeleteAsset(NEW_SCENE_PATH);
        if (!AssetDatabase.CopyAsset(SOURCE_SCENE_PATH, NEW_SCENE_PATH))
        {
            EditorUtility.DisplayDialog("Build Level 2", "Could not copy " + SOURCE_SCENE_PATH, "OK");
            return;
        }

        Scene scene = EditorSceneManager.OpenScene(NEW_SCENE_PATH, OpenSceneMode.Single);

        // Remember how level 1 sorted its background and ground, so the new art layers the same way
        SpriteRenderer oldBg = findRoot(scene, "BackgroundGroup")?
            .GetComponentsInChildren<SpriteRenderer>(true).FirstOrDefault(r => r.sprite != null);
        SpriteRenderer oldGround = findRoot(scene, "Ground")?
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
        SerializedObject parallax = new SerializedObject(bg.AddComponent<ParallaxLayer>());
        parallax.FindProperty("parallaxFactor").floatValue = 0.5f;
        parallax.FindProperty("loop").boolValue = false;
        parallax.ApplyModifiedPropertiesWithoutUndo();

        // 3. Level pieces (sprite + collider on each)
        if (!createLevelArt(groundLayer, groundOrder))
            return;

        // 4. Level bounds (camera stops at the edges of the art)
        GameObject bounds = findRoot(scene, "LevelBounds");
        if (bounds != null)
        {
            bounds.transform.position = Vector3.zero;
            bounds.transform.localScale = Vector3.one;
            BoxCollider2D b = bounds.GetComponent<BoxCollider2D>();
            if (b != null)
            {
                b.offset = Vector2.zero;
                b.size = new Vector2(LEVEL_WIDTH, LEVEL_HEIGHT);
                b.isTrigger = true;
            }
        }

        // Invisible wall on the left edge of the art (the right wall is one of the pieces)
        GameObject wallLeft = findRoot(scene, "WallLeft");
        if (wallLeft != null)
        {
            wallLeft.transform.position = new Vector3(-LEVEL_WIDTH / 2f - 0.25f, 0f, 0f);
            wallLeft.transform.localScale = Vector3.one;
            BoxCollider2D w = wallLeft.GetComponent<BoxCollider2D>();
            if (w != null)
            {
                w.offset = Vector2.zero;
                w.size = new Vector2(0.5f, LEVEL_HEIGHT + 6f);
            }
        }

        // 5. Player start + camera start (camera near the player so parallax doesn't jump on frame 1)
        PlayerMovement player = Object.FindObjectsByType<PlayerMovement>(FindObjectsInactive.Include, FindObjectsSortMode.None).FirstOrDefault();
        if (player != null)
            player.transform.position = PLAYER_START;

        CameraFollow cam = Object.FindObjectsByType<CameraFollow>(FindObjectsInactive.Include, FindObjectsSortMode.None).FirstOrDefault();
        if (cam != null)
            cam.transform.position = new Vector3(-0.78f, LEVEL_HEIGHT / 2f - 2.6f, cam.transform.position.z);

        // 6. Exit trigger in the bottom-left tunnel -> back to the main menu for now
        GoToNextLevel exit = Object.FindObjectsByType<GoToNextLevel>(FindObjectsInactive.Include, FindObjectsSortMode.None).FirstOrDefault();
        if (exit != null)
        {
            exit.transform.position = EXIT_POSITION;
            BoxCollider2D e = exit.GetComponent<BoxCollider2D>();
            if (e != null)
            {
                e.offset = Vector2.zero;
                e.size = new Vector2(0.6f, 0.8f);
                e.isTrigger = true;
            }
            setNextScene(exit, "MainMenu");
        }

        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);

        // 7. Add to build list so SceneManager.LoadScene can find it
        var scenes = EditorBuildSettings.scenes.ToList();
        if (!scenes.Any(sc => sc.path == NEW_SCENE_PATH))
        {
            scenes.Add(new EditorBuildSettingsScene(NEW_SCENE_PATH, true));
            EditorBuildSettings.scenes = scenes.ToArray();
        }

        // 8. Level 1's end trigger now leads to the new level 2
        Scene level1 = EditorSceneManager.OpenScene(SOURCE_SCENE_PATH, OpenSceneMode.Single);
        foreach (GoToNextLevel t in Object.FindObjectsByType<GoToNextLevel>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            setNextScene(t, NEW_SCENE_NAME);
        EditorSceneManager.MarkSceneDirty(level1);
        EditorSceneManager.SaveScene(level1);

        EditorSceneManager.OpenScene(NEW_SCENE_PATH, OpenSceneMode.Single);
        EditorUtility.DisplayDialog("Build Level 2",
            "Created " + NEW_SCENE_PATH + "\n\nlevel1's end trigger now loads " + NEW_SCENE_NAME +
            ".\nThe original level2 scene was not changed.", "OK");
    }

    //function: rebuildPlatforms
    //purpose: menu item; deletes and re-creates only "Level2Art" in level2_new
    [MenuItem("Tools/Rebuild Level 2 Platforms")]
    private static void rebuildPlatforms()
    {
        if (AssetDatabase.LoadAssetAtPath<SceneAsset>(NEW_SCENE_PATH) == null)
        {
            EditorUtility.DisplayDialog("Rebuild Level 2 Platforms",
                NEW_SCENE_PATH + " doesn't exist yet. Run Tools > Build Level 2 (new art) first.", "OK");
            return;
        }
        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
            return;

        Scene scene = EditorSceneManager.OpenScene(NEW_SCENE_PATH, OpenSceneMode.Single);

        // Keep the same sorting as the current level art (if there is one)
        int layer = 0, order = 0;
        GameObject oldArt = findRoot(scene, "Level2Art");
        if (oldArt != null)
        {
            SpriteRenderer r = oldArt.GetComponentsInChildren<SpriteRenderer>(true).FirstOrDefault()
                               ?? oldArt.GetComponent<SpriteRenderer>();
            if (r != null) { layer = r.sortingLayerID; order = r.sortingOrder; }
            Object.DestroyImmediate(oldArt);
        }

        if (!createLevelArt(layer, order))
            return;

        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
        EditorUtility.DisplayDialog("Rebuild Level 2 Platforms",
            "Level2Art rebuilt: each block/platform is now its own object (sprite + collider).", "OK");
    }

    //function: createLevelArt
    //purpose: creates "Level2Art" with one child per piece, each with a
    //SpriteRenderer + BoxCollider2D on the same object; false on failure
    private static bool createLevelArt(int sortingLayer, int sortingOrder)
    {
        GameObject art = new GameObject("Level2Art");
        art.transform.position = Vector3.zero;

        foreach (var p in PIECES)
        {
            Sprite sprite = prepareSprite(PIECES_FOLDER + "lvl2_" + p.name + ".png");
            if (sprite == null)
            {
                EditorUtility.DisplayDialog("Level 2", "Missing sprite: " + PIECES_FOLDER + "lvl2_" + p.name + ".png", "OK");
                Object.DestroyImmediate(art);
                return false;
            }

            Vector2 cutCenter = centerInWorld(p.cut);
            Vector2 bodyCenter = centerInWorld(p.body);

            GameObject piece = new GameObject(p.name);
            piece.transform.SetParent(art.transform, false);
            piece.transform.localPosition = cutCenter;

            SpriteRenderer sr = piece.AddComponent<SpriteRenderer>();
            sr.sprite = sprite;
            sr.sortingLayerID = sortingLayer;
            sr.sortingOrder = sortingOrder;

            BoxCollider2D col = piece.AddComponent<BoxCollider2D>();
            col.size = new Vector2(p.body.width / PIXELS_PER_UNIT, p.body.height / PIXELS_PER_UNIT);
            col.offset = bodyCenter - cutCenter;   // collider sits on the stone, under the spikes
        }
        return true;
    }

    //function: bodySize
    //purpose: returns the size of a piece's solid (collider) part in world units
    internal static Vector2 bodySize(string pieceName)
    {
        var p = PIECES.First(x => x.name == pieceName);
        return new Vector2(p.body.width / PIXELS_PER_UNIT, p.body.height / PIXELS_PER_UNIT);
    }

    //function: createPiece
    //purpose: creates one level piece anywhere (used by the boss room), placed
    //so its collider's top-centre is at (bodyCenterX, bodyTopY);
    //flip = mirror left/right (sprite and collider)
    internal static GameObject createPiece(string pieceName, Transform parent, float bodyCenterX, float bodyTopY,
                                           bool flip, int sortingLayer, int sortingOrder)
    {
        var p = PIECES.First(x => x.name == pieceName);
        Sprite sprite = prepareSprite(PIECES_FOLDER + "lvl2_" + p.name + ".png");
        if (sprite == null)
            return null;

        Vector2 cutCenter = centerInWorld(p.cut);
        Vector2 bodyCenter = centerInWorld(p.body);
        Vector2 colliderOffset = bodyCenter - cutCenter;
        Vector2 bodyTopToCut = cutCenter - new Vector2(bodyCenter.x, bodyCenter.y + p.body.height / (2f * PIXELS_PER_UNIT));
        if (flip)
        {
            colliderOffset.x = -colliderOffset.x;
            bodyTopToCut.x = -bodyTopToCut.x;
        }

        GameObject piece = new GameObject(p.name);
        piece.transform.SetParent(parent, false);
        piece.transform.localPosition = new Vector2(bodyCenterX, bodyTopY) + bodyTopToCut;

        SpriteRenderer sr = piece.AddComponent<SpriteRenderer>();
        sr.sprite = sprite;
        sr.flipX = flip;
        sr.sortingLayerID = sortingLayer;
        sr.sortingOrder = sortingOrder;

        BoxCollider2D col = piece.AddComponent<BoxCollider2D>();
        col.size = new Vector2(p.body.width / PIXELS_PER_UNIT, p.body.height / PIXELS_PER_UNIT);
        col.offset = colliderOffset;
        return piece;
    }

    //function: px
    //purpose: makes a pixel rectangle from inclusive left/top/right/bottom
    //(top-left origin)
    private static RectInt px(int left, int top, int right, int bottom)
    {
        return new RectInt(left, top, right - left + 1, bottom - top + 1);
    }

    //function: centerInWorld
    //purpose: returns the center of a pixel rectangle in world units
    //(image centered on 0,0, 100 pixels per unit)
    private static Vector2 centerInWorld(RectInt r)
    {
        float cx = r.x + r.width / 2f;
        float cy = r.y + r.height / 2f;
        return new Vector2(cx / PIXELS_PER_UNIT - LEVEL_WIDTH / 2f, LEVEL_HEIGHT / 2f - cy / PIXELS_PER_UNIT);
    }

    //function: setNextScene
    //purpose: sets which scene an end-of-level trigger loads
    internal static void setNextScene(GoToNextLevel trigger, string sceneName)
    {
        SerializedObject so = new SerializedObject(trigger);
        so.FindProperty("nextLevelSceneName").stringValue = sceneName;
        so.ApplyModifiedPropertiesWithoutUndo();
    }

    //function: findRoot
    //purpose: returns the top-level object with the given name (or null)
    internal static GameObject findRoot(Scene scene, string name)
    {
        return scene.GetRootGameObjects().FirstOrDefault(g => g.name == name);
    }

    //function: prepareSprite
    //purpose: makes sure an image imports as ONE sprite, centered, 100 pixels
    //per unit (the position numbers above assume exactly that); returns it
    internal static Sprite prepareSprite(string path)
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
        importer.spritePixelsPerUnit = PIXELS_PER_UNIT;
        importer.maxTextureSize = 2048;
        importer.SaveAndReimport();

        return AssetDatabase.LoadAssetAtPath<Sprite>(path);
    }
}
