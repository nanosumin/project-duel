using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

public static class Phase3SceneSetup
{
    private const string MenuPath = "Project Duel/Setup Phase 3 Scene (Duel)";
    private const string CharacterModelPath = "Assets/StarterAssets/ThirdPersonController/Character/Models/Armature.fbx";
    private const string AnimatorControllerPath = "Assets/StarterAssets/ThirdPersonController/Character/Animations/StarterAssetsThirdPerson.controller";
    private const string VisualChildName = "Visual";

    private static readonly Vector3 PlayerSpawn = new Vector3(0f, 1f, -9f);
    private static readonly Vector3 OpponentSpawn = new Vector3(0f, 1f, 9f);

    [MenuItem(MenuPath)]
    public static void SetupScene()
    {
        Phase1SceneSetup.SetupScene();

        PlayerMovement player = Object.FindFirstObjectByType<PlayerMovement>();
        if (player == null)
        {
            Debug.LogError("Phase 3 setup failed: no Player found in the scene.");
            return;
        }

        RemovePracticeRange(player.gameObject);
        EnlargeFloor();

        DuelCombatant playerCombatant = SetupPlayer(player.gameObject);
        DuelCombatant opponentCombatant = SetupOpponent(player.transform);
        SetupDuelManager(playerCombatant, opponentCombatant);

        EditorSceneManager.MarkSceneDirty(SceneManager.GetActiveScene());
        Debug.Log("Phase 3 setup complete. Press Play: slow-mo predict, lock a shot, then dodge.");
    }

    private static void RemovePracticeRange(GameObject player)
    {
        Weapon freeFireWeapon = player.GetComponent<Weapon>();
        if (freeFireWeapon != null)
        {
            Undo.DestroyObjectImmediate(freeFireWeapon);
        }

        GameObject targets = GameObject.Find("Targets");
        if (targets != null)
        {
            Undo.DestroyObjectImmediate(targets);
        }
    }

    private static void EnlargeFloor()
    {
        GameObject floor = GameObject.Find("Floor");
        if (floor != null)
        {
            floor.transform.localScale = new Vector3(4f, 1f, 4f);
        }
    }

    private static DuelCombatant SetupPlayer(GameObject player)
    {
        player.name = "Player";
        player.transform.SetPositionAndRotation(PlayerSpawn, Quaternion.identity);

        EnsureComponent<Crosshair>(player);
        EnsureComponent<Health>(player);
        DuelCombatant combatant = EnsureComponent<DuelCombatant>(player);
        EnsureComponent<PlayerDuelInput>(player);
        ApplyCharacterVisual(player, hideOwnBody: true);

        Camera playerCamera = player.GetComponentInChildren<Camera>();

        SerializedObject serialized = new SerializedObject(combatant);
        serialized.FindProperty("displayName").stringValue = "YOU";
        serialized.FindProperty("showOwnMarker").boolValue = true;

        if (playerCamera != null)
        {
            serialized.FindProperty("aimSource").objectReferenceValue = playerCamera.transform;
        }

        serialized.ApplyModifiedPropertiesWithoutUndo();

        return combatant;
    }

    private static DuelCombatant SetupOpponent(Transform playerTransform)
    {
        GameObject opponent = GameObject.Find("Opponent");

        if (opponent == null)
        {
            opponent = GameObject.CreatePrimitive(PrimitiveType.Capsule);
            Undo.RegisterCreatedObjectUndo(opponent, "Create Opponent");
            opponent.name = "Opponent";
            Object.DestroyImmediate(opponent.GetComponent<CapsuleCollider>());
        }

        opponent.transform.SetPositionAndRotation(OpponentSpawn, Quaternion.Euler(0f, 180f, 0f));

        CharacterController controller = EnsureComponent<CharacterController>(opponent);
        controller.height = 2f;
        controller.radius = 0.5f;
        controller.center = Vector3.zero;

        EnsureComponent<Health>(opponent);
        DuelCombatant combatant = EnsureComponent<DuelCombatant>(opponent);
        AIDuelOpponent ai = EnsureComponent<AIDuelOpponent>(opponent);
        ApplyCharacterVisual(opponent, hideOwnBody: false);

        Transform aimPoint = opponent.transform.Find("AimPoint");
        if (aimPoint == null)
        {
            GameObject aimObject = new GameObject("AimPoint");
            aimObject.transform.SetParent(opponent.transform);
            aimPoint = aimObject.transform;
        }

        aimPoint.localPosition = new Vector3(0f, 0.6f, 0f);
        aimPoint.localRotation = Quaternion.identity;

        SerializedObject serializedCombatant = new SerializedObject(combatant);
        serializedCombatant.FindProperty("displayName").stringValue = "OPPONENT";
        serializedCombatant.FindProperty("showOwnMarker").boolValue = false;
        serializedCombatant.FindProperty("aimSource").objectReferenceValue = aimPoint;
        serializedCombatant.ApplyModifiedPropertiesWithoutUndo();

        SerializedObject serializedAI = new SerializedObject(ai);
        serializedAI.FindProperty("target").objectReferenceValue = playerTransform;
        serializedAI.ApplyModifiedPropertiesWithoutUndo();

        return combatant;
    }

    private static void SetupDuelManager(DuelCombatant player, DuelCombatant opponent)
    {
        DuelManager manager = Object.FindFirstObjectByType<DuelManager>();

        if (manager == null)
        {
            GameObject managerObject = GameObject.Find("GameManager") ?? new GameObject("DuelManager");
            Undo.RegisterCreatedObjectUndo(managerObject, "Create DuelManager");
            manager = Undo.AddComponent<DuelManager>(managerObject);
        }

        EnsureComponent<DuelHUD>(manager.gameObject);

        SerializedObject serialized = new SerializedObject(manager);
        serialized.FindProperty("player").objectReferenceValue = player;
        serialized.FindProperty("opponent").objectReferenceValue = opponent;
        serialized.ApplyModifiedPropertiesWithoutUndo();
    }

    private static void ApplyCharacterVisual(GameObject target, bool hideOwnBody)
    {
        GameObject model = AssetDatabase.LoadAssetAtPath<GameObject>(CharacterModelPath);
        if (model == null)
        {
            Debug.LogWarning($"Character model not found at {CharacterModelPath}. Keeping the capsule mesh.");
            return;
        }

        MeshFilter meshFilter = target.GetComponent<MeshFilter>();
        if (meshFilter != null)
        {
            Undo.DestroyObjectImmediate(meshFilter);
        }

        MeshRenderer meshRenderer = target.GetComponent<MeshRenderer>();
        if (meshRenderer != null)
        {
            Undo.DestroyObjectImmediate(meshRenderer);
        }

        Transform visual = target.transform.Find(VisualChildName);
        if (visual == null)
        {
            GameObject instance = (GameObject)PrefabUtility.InstantiatePrefab(model);
            Undo.RegisterCreatedObjectUndo(instance, "Create Character Visual");
            instance.name = VisualChildName;
            instance.transform.SetParent(target.transform, false);
            visual = instance.transform;
        }

        CharacterController controller = target.GetComponent<CharacterController>();
        float feetOffset = controller != null ? controller.center.y - controller.height * 0.5f : -1f;
        visual.localPosition = new Vector3(0f, feetOffset, 0f);
        visual.localRotation = Quaternion.identity;

        Animator animator = visual.GetComponent<Animator>();
        if (animator == null)
        {
            animator = visual.gameObject.AddComponent<Animator>();
        }

        RuntimeAnimatorController animatorController = AssetDatabase.LoadAssetAtPath<RuntimeAnimatorController>(AnimatorControllerPath);
        if (animatorController != null)
        {
            animator.runtimeAnimatorController = animatorController;
        }

        if (hideOwnBody)
        {
            // First person: the body still casts a shadow but never blocks the camera.
            foreach (Renderer renderer in visual.GetComponentsInChildren<Renderer>(true))
            {
                renderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.ShadowsOnly;
            }
        }

        CharacterAnimatorDriver driver = EnsureComponent<CharacterAnimatorDriver>(target);
        SerializedObject serializedDriver = new SerializedObject(driver);
        serializedDriver.FindProperty("animator").objectReferenceValue = animator;
        serializedDriver.ApplyModifiedPropertiesWithoutUndo();
    }

    private static T EnsureComponent<T>(GameObject target) where T : Component
    {
        T existing = target.GetComponent<T>();
        return existing != null ? existing : Undo.AddComponent<T>(target);
    }
}
