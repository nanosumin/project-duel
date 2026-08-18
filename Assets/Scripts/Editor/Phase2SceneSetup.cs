using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

public static class Phase2SceneSetup
{
    private const string MenuPath = "Project Duel/Setup Phase 2 Scene (Shooting)";
    private const string TargetsRootName = "Targets";

    [MenuItem(MenuPath)]
    public static void SetupScene()
    {
        Phase1SceneSetup.SetupScene();

        PlayerMovement player = Object.FindFirstObjectByType<PlayerMovement>();
        if (player == null)
        {
            Debug.LogError("Phase 2 setup failed: no Player found in the scene.");
            return;
        }

        EnsureComponent<Weapon>(player.gameObject);
        EnsureComponent<Crosshair>(player.gameObject);
        EnsureTargets();

        EditorSceneManager.MarkSceneDirty(SceneManager.GetActiveScene());
        Debug.Log("Phase 2 setup complete. Press Play, then left click to shoot the targets.");
    }

    private static T EnsureComponent<T>(GameObject target) where T : Component
    {
        T existing = target.GetComponent<T>();
        if (existing != null)
        {
            return existing;
        }

        return Undo.AddComponent<T>(target);
    }

    private static void EnsureTargets()
    {
        if (GameObject.Find(TargetsRootName) != null)
        {
            return;
        }

        GameObject root = new GameObject(TargetsRootName);
        Undo.RegisterCreatedObjectUndo(root, "Create Targets");

        Vector3[] positions =
        {
            new Vector3(-3f, 1f, 8f),
            new Vector3(0f, 1f, 10f),
            new Vector3(3f, 1f, 8f)
        };

        for (int i = 0; i < positions.Length; i++)
        {
            GameObject target = GameObject.CreatePrimitive(PrimitiveType.Capsule);
            target.name = $"Target {i + 1}";
            target.transform.SetParent(root.transform);
            target.transform.position = positions[i];

            target.AddComponent<Health>();
            target.AddComponent<TargetDummy>();
        }
    }
}
