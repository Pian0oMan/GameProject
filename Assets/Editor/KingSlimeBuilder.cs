/***************************************************************
*file: KingSlimeBuilder.cs
*author: Aleksandr Andriyan
*class: CS 4700 – Game Development
*assignment: Final Program
*date last modified: 12/5/2026
*
*purpose: Editor-only tool. Menu: Tools > Build King Slime Prefab.
*Creates the King Slime's animations (KingSlimeLeft from kingSlime_0..3,
*KingSlimeRight from kingSlime_4..7), its Animator controller, and the
*KingSlime prefab (sprite + flash material, Rigidbody2D, collider,
*Animator, and Craig's boss scripts: BossHealth 10 HP, BossMovement,
*BossAttack), plus the Shockwave prefab (shockwave.png) its landing
*attack sends out.
*Tools > Build Boss Room uses this too, and places the boss in the room.
*
****************************************************************/
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEditor.Animations;
using UnityEngine;

public static class KingSlimeBuilder
{
    private const string SPRITE_PATH = "Assets/Sprites/kingSlime.png";
    private const string FLASH_MATERIAL_PATH = "Assets/Shaders/PlayerFlash.mat";
    private const string SHOCKWAVE_SPRITE_PATH = "Assets/Sprites/shockwave.png";
    private const string LEFT_CLIP_PATH = "Assets/Animations/KingSlimeLeft.anim";
    private const string RIGHT_CLIP_PATH = "Assets/Animations/KingSlimeRight.anim";
    private const string CONTROLLER_PATH = "Assets/Animations/KingSlime.controller";
    internal const string PREFAB_PATH = "Assets/Prefabs/KingSlime.prefab";
    private const string WAVE_PREFAB_PATH = "Assets/Prefabs/Shockwave.prefab";

    private const float BOSS_SCALE = 2.8f;
    private const int BOSS_HEALTH = 10;
    private const float BOSS_DESTROY_DELAY = 0.1f;
    private const float BOSS_TOUCH_COOLDOWN = 1.2f;
    private const int WAVE_SORTING_ORDER = 2;   // drawn in front of the boss and the level
    private const float FRAME_TIME = 1f / 6f;   // same speed as the normal slime

    //function: buildMenu
    //purpose: menu item; builds the prefab and selects it
    [MenuItem("Tools/Build King Slime Prefab")]
    private static void buildMenu()
    {
        GameObject prefab = createPrefab();
        if (prefab != null)
        {
            Selection.activeObject = prefab;
            EditorUtility.DisplayDialog("King Slime", "Created " + PREFAB_PATH +
                "\n\nUse Tools > Build Boss Room to put it in a level.", "OK");
        }
    }

    //function: createPrefab
    //purpose: builds the animations, controller and prefab; returns the
    //prefab (or null on failure)
    internal static GameObject createPrefab()
    {
        Dictionary<string, Sprite> frames = AssetDatabase.LoadAllAssetsAtPath(SPRITE_PATH)
            .OfType<Sprite>().ToDictionary(s => s.name);
        if (!Enumerable.Range(0, 8).All(i => frames.ContainsKey("kingSlime_" + i)))
        {
            EditorUtility.DisplayDialog("King Slime", "kingSlime.png needs to be sliced into 8 sprites (kingSlime_0..7).", "OK");
            return null;
        }

        // 1. Animation clips
        AnimationClip left = makeClip(LEFT_CLIP_PATH, "KingSlimeLeft",
            frames["kingSlime_0"], frames["kingSlime_1"], frames["kingSlime_2"], frames["kingSlime_3"]);
        AnimationClip right = makeClip(RIGHT_CLIP_PATH, "KingSlimeRight",
            frames["kingSlime_4"], frames["kingSlime_5"], frames["kingSlime_6"], frames["kingSlime_7"]);

        // 2. Animator controller (state names must match KingSlime.playAnim)
        AssetDatabase.DeleteAsset(CONTROLLER_PATH);
        AnimatorController controller = AnimatorController.CreateAnimatorControllerAtPath(CONTROLLER_PATH);
        AnimatorStateMachine sm = controller.layers[0].stateMachine;
        AnimatorState leftState = sm.AddState("KingSlimeLeft");
        leftState.motion = left;
        AnimatorState rightState = sm.AddState("KingSlimeRight");
        rightState.motion = right;
        sm.defaultState = leftState;

        // 3. Prefab
        GameObject boss = new GameObject("KingSlime");
        boss.transform.localScale = Vector3.one * BOSS_SCALE;

        SpriteRenderer sr = boss.AddComponent<SpriteRenderer>();
        sr.sprite = frames["kingSlime_0"];
        sr.sortingOrder = 1;   // same as the normal slime
        Material flash = AssetDatabase.LoadAssetAtPath<Material>(FLASH_MATERIAL_PATH);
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

        // Craig's boss scripts (health first: BossAttack listens to its onDeath event)
        SerializedObject hp = new SerializedObject(boss.AddComponent<BossHealth>());
        hp.FindProperty("maxHealth").intValue = BOSS_HEALTH;
        hp.FindProperty("destroyDelay").floatValue = BOSS_DESTROY_DELAY;
        hp.ApplyModifiedPropertiesWithoutUndo();

        boss.AddComponent<BossMovement>();

        SerializedObject attack = new SerializedObject(boss.AddComponent<BossAttack>());
        attack.FindProperty("touchCooldown").floatValue = BOSS_TOUCH_COOLDOWN;
        attack.FindProperty("wavePrefab").objectReferenceValue = createWavePrefab();
        attack.ApplyModifiedPropertiesWithoutUndo();

        GameObject prefab = PrefabUtility.SaveAsPrefabAsset(boss, PREFAB_PATH);
        Object.DestroyImmediate(boss);
        return prefab;
    }

    //function: createWavePrefab
    //purpose: makes the Shockwave prefab (just a sprite; BossAttack moves it)
    //and returns it (null if shockwave.png is missing)
    private static GameObject createWavePrefab()
    {
        Sprite sprite = Level2Builder.prepareSprite(SHOCKWAVE_SPRITE_PATH);
        if (sprite == null)
            return null;

        GameObject wave = new GameObject("Shockwave");
        SpriteRenderer sr = wave.AddComponent<SpriteRenderer>();
        sr.sprite = sprite;
        sr.sortingOrder = WAVE_SORTING_ORDER;

        GameObject prefab = PrefabUtility.SaveAsPrefabAsset(wave, WAVE_PREFAB_PATH);
        Object.DestroyImmediate(wave);
        return prefab;
    }

    //function: makeClip
    //purpose: creates a looping sprite animation clip from the given frames
    private static AnimationClip makeClip(string path, string name, params Sprite[] sprites)
    {
        AssetDatabase.DeleteAsset(path);
        AnimationClip clip = new AnimationClip { name = name, frameRate = 60f };

        EditorCurveBinding binding = EditorCurveBinding.PPtrCurve("", typeof(SpriteRenderer), "m_Sprite");
        ObjectReferenceKeyframe[] keys = new ObjectReferenceKeyframe[sprites.Length + 1];
        for (int i = 0; i < sprites.Length; i++)
            keys[i] = new ObjectReferenceKeyframe { time = i * FRAME_TIME, value = sprites[i] };
        // repeat the first frame at the end so the loop holds the last frame for a full beat
        keys[sprites.Length] = new ObjectReferenceKeyframe { time = sprites.Length * FRAME_TIME, value = sprites[0] };
        AnimationUtility.SetObjectReferenceCurve(clip, binding, keys);

        AnimationClipSettings settings = AnimationUtility.GetAnimationClipSettings(clip);
        settings.loopTime = true;
        AnimationUtility.SetAnimationClipSettings(clip, settings);

        AssetDatabase.CreateAsset(clip, path);
        return clip;
    }
}
