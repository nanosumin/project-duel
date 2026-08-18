using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

public static class Phase1SceneSetup
{
    private const string MenuPath = "Project Duel/Setup Phase 1 Scene";

    [MenuItem(MenuPath)]
    public static void SetupScene()
    {
        EnsureGameManager();
        EnsureFloor();
        EnsurePlayer();

        EditorSceneManager.MarkSceneDirty(SceneManager.GetActiveScene());
        Debug.Log("Phase 1 scene setup complete. Press Play to test FPS movement (WASD, mouse, Shift, Space).");
    }

    private static void EnsureGameManager()
    {
        GameManager existing = Object.FindFirstObjectByType<GameManager>();
        if (existing != null)
        {
            return;
        }

        GameObject managerObject = new GameObject("GameManager");
        Undo.RegisterCreatedObjectUndo(managerObject, "Create GameManager");
        managerObject.AddComponent<GameManager>();
    }

    private static void EnsureFloor()
    {
        if (GameObject.Find("Floor") != null)
        {
            return;
        }

        GameObject floor = GameObject.CreatePrimitive(PrimitiveType.Plane);
        Undo.RegisterCreatedObjectUndo(floor, "Create Floor");
        floor.name = "Floor";
        floor.transform.position = Vector3.zero;
        floor.transform.localScale = new Vector3(2f, 1f, 2f);
    }

    private static void EnsurePlayer()
    {
        PlayerMovement existingPlayer = Object.FindFirstObjectByType<PlayerMovement>();
        if (existingPlayer != null)
        {
            return;
        }

        GameObject player = GameObject.CreatePrimitive(PrimitiveType.Capsule);
        Undo.RegisterCreatedObjectUndo(player, "Create Player");
        player.name = "Player";
        player.transform.position = new Vector3(0f, 1f, 0f);

        Object.DestroyImmediate(player.GetComponent<CapsuleCollider>());

        CharacterController controller = player.AddComponent<CharacterController>();
        controller.height = 2f;
        controller.radius = 0.5f;
        controller.center = Vector3.zero;

        Camera mainCamera = Camera.main;
        Transform cameraTransform;

        if (mainCamera == null)
        {
            GameObject cameraObject = new GameObject("Main Camera");
            Undo.RegisterCreatedObjectUndo(cameraObject, "Create Main Camera");
            cameraObject.tag = "MainCamera";
            mainCamera = cameraObject.AddComponent<Camera>();
            cameraObject.AddComponent<AudioListener>();
            cameraTransform = cameraObject.transform;
        }
        else
        {
            cameraTransform = mainCamera.transform;
            Undo.SetTransformParent(cameraTransform, player.transform, "Parent Camera To Player");
        }

        cameraTransform.SetParent(player.transform);
        cameraTransform.localPosition = new Vector3(0f, 0.6f, 0f);
        cameraTransform.localRotation = Quaternion.identity;

        PlayerMovement movement = player.AddComponent<PlayerMovement>();

        SerializedObject serializedMovement = new SerializedObject(movement);
        serializedMovement.FindProperty("cameraTransform").objectReferenceValue = cameraTransform;
        serializedMovement.ApplyModifiedPropertiesWithoutUndo();
    }
}
