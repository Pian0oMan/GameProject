using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEditor.Animations;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

// Editor-only helper. Menu: Tools > Build King Slime Boss
//
// Creates:
//  - Assets/Animations/KingSlimeLeft.anim  (kingSlime_0..3, top row)
//  - Assets/Animations/KingSlimeRight.anim (kingSlime_4..7, bottom row)
//  - Assets/Animations/KingSlime.controller (states KingSlimeLeft / KingSlimeRight)
//  - Assets/Prefabs/KingSlime.prefab (sprite + flash material, Rigidbody2D, collider,
//    Animator, SlimeHealth 10 HP, SlimeDamage, KingSlime)
// Then places the boss on the floor of level2_new and makes the level exit
// stay hidden until the boss is dead.
public static class KingSlimeBuilder
{
    const string SpritePath = "Assets/Sprites/kingSlime.png";
    const string FlashMaterialPath = "Assets/Shaders/PlayerFlash.mat";
    const string LeftClipPath = "Assets/Animations/KingSlimeLeft.anim";
    const string RightClipPath = "Assets/Animations/KingSlimeRight.anim";
    const string ControllerPath = "Assets/Animations/KingSlime.controller";
    const string PrefabPath = "Assets/Prefabs/KingSlime.prefab";
    const string LevelScenePath = "Assets/Scenes/level2_new.unity";

    const float BossScale = 2.8f;
    const int BossHealth = 10;
    const float FrameTime = 1f / 6f;   // same speed as the normal slime

    // Bottom of the shaft, left of the lowest platform (bottom-centre pivot, so y = floor height)
    static readonly Vector3 BossPosition = new Vector3(0f, -6.1f, 0f);

    [MenuItem("Tools/Build King Slime Boss")]
    static void Build()
    {
        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
            return;

        Dictionary<string, Sprite> frames = AssetDatabase.LoadAllAssetsAtPath(SpritePath)
            .OfType<Sprite>().ToDictionary(s => s.name);
        if (frames.Count < 8)
        {
            EditorUtility.DisplayDialog("King Slime", "kingSlime.png needs to be sliced into 8 sprites (kingSlime_0..7).", "OK");
            return;
        }

        // 1. Animation clips
        AnimationClip left = MakeClip(LeftClipPath, "KingSlimeLeft",
            frames["kingSlime_0"], frames["kingSlime_1"], frames["kingSlime_2"], frames["kingSlime_3"]);
        AnimationClip right = MakeClip(RightClipPath, "KingSlimeRight",
            frames["kingSlime_4"], frames["kingSlime_5"], frames["kingSlime_6"], frames["kingSlime_7"]);

        // 2. Animator controller (state names must match KingSlime.PlayAnim)
        AssetDatabase.DeleteAsset(ControllerPath);
        AnimatorController controller = AnimatorController.CreateAnimatorControllerAtPath(ControllerPath);
        AnimatorStateMachine sm = controller.layers[0].stateMachine;
        AnimatorState leftState = sm.AddState("KingSlimeLeft");
        leftState.motion = left;
        AnimatorState rightState = sm.AddState("KingSlimeRight");
        rightState.motion = right;
        sm.defaultState = leftState;

        // 3. Prefab
        GameObject boss = new GameObject("KingSlime");
        boss.transform.localScale = Vector3.one * BossScale;

        SpriteRenderer sr = boss.AddComponent<SpriteRenderer>();
        sr.sprite = frames["kingSlime_0"];
        sr.sortingOrder = 1;   // same as the normal slime
        Material flash = AssetDatabase.LoadAssetAtPath<Material>(FlashMaterialPath);
        if (flash != null) sr.sharedMaterial = flash;   // needed for the white hit flash

        Rigidbody2D rb = boss.AddComponent<Rigidbody2D>();
        rb.mass = 50f;                  // heavy: the player can't shove it around
        rb.freezeRotation = true;
        rb.interpolation = RigidbodyInterpolation2D.Interpolate;
        rb.collisionDetectionMode = CollisionDetectionMode2D.Continuous;

        BoxCollider2D col = boss.AddComponent<BoxCollider2D>();
        col.size = new Vector2(0.58f, 0.42f);
        col.offset = new Vector2(0f, 0.21f);   // pivot is at the bottom, so lift the box up

        Animator anim = boss.AddComponent<Animator>();
        anim.runtimeAnimatorController = controller;

        SlimeHealth hp = boss.AddComponent<SlimeHealth>();
        hp.health = BossHealth;

        SlimeDamage dmg = boss.AddComponent<SlimeDamage>();
        dmg.attackCooldown = 1.2f;

        boss.AddComponent<KingSlime>();

        GameObject prefab = PrefabUtility.SaveAsPrefabAsset(boss, PrefabPath);
        Object.DestroyImmediate(boss);

        // 4. Put it in level2_new
        if (AssetDatabase.LoadAssetAtPath<SceneAsset>(LevelScenePath) == null)
        {
            EditorUtility.DisplayDialog("King Slime",
                "Made the KingSlime prefab, but " + LevelScenePath + " doesn't exist yet.\n" +
                "Run Tools > Build Level 2 (new art) first, then run this again.", "OK");
            return;
        }

        Scene scene = EditorSceneManager.OpenScene(LevelScenePath, OpenSceneMode.Single);

        // Remove an older boss if this is run twice
        foreach (GameObject root in scene.GetRootGameObjects())
            if (root.name == "KingSlime") Object.DestroyImmediate(root);

        GameObject instance = (GameObject)PrefabUtility.InstantiatePrefab(prefab, scene);
        instance.transform.position = BossPosition;

        KingSlime king = instance.GetComponent<KingSlime>();
        PlayerMovement player = Object.FindObjectsByType<PlayerMovement>(FindObjectsInactive.Include, FindObjectsSortMode.None).FirstOrDefault();
        if (player != null) king.player = player.transform;
        GoToNextLevel exit = Object.FindObjectsByType<GoToNextLevel>(FindObjectsInactive.Include, FindObjectsSortMode.None).FirstOrDefault();
        if (exit != null) king.unlockOnDeath = exit.gameObject;
        EditorUtility.SetDirty(king);

        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
        Selection.activeGameObject = instance;

        EditorUtility.DisplayDialog("King Slime",
            "King Slime boss created and placed in level2_new.\n\n" +
            "Tweak it on the KingSlime object: Slime Health (HP), King Slime (speed, jump, wake-up range).", "OK");
    }

    static AnimationClip MakeClip(string path, string name, params Sprite[] sprites)
    {
        AssetDatabase.DeleteAsset(path);
        AnimationClip clip = new AnimationClip { name = name, frameRate = 60f };

        EditorCurveBinding binding = EditorCurveBinding.PPtrCurve("", typeof(SpriteRenderer), "m_Sprite");
        ObjectReferenceKeyframe[] keys = new ObjectReferenceKeyframe[sprites.Length + 1];
        for (int i = 0; i < sprites.Length; i++)
            keys[i] = new ObjectReferenceKeyframe { time = i * FrameTime, value = sprites[i] };
        // repeat the first frame at the end so the loop holds the last frame for a full beat
        keys[sprites.Length] = new ObjectReferenceKeyframe { time = sprites.Length * FrameTime, value = sprites[0] };
        AnimationUtility.SetObjectReferenceCurve(clip, binding, keys);

        AnimationClipSettings settings = AnimationUtility.GetAnimationClipSettings(clip);
        settings.loopTime = true;
        AnimationUtility.SetAnimationClipSettings(clip, settings);

        AssetDatabase.CreateAsset(clip, path);
        return clip;
    }
}
