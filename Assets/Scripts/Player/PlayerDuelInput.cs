using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(DuelCombatant))]
public class PlayerDuelInput : MonoBehaviour
{
    private DuelCombatant combatant;

    void Awake()
    {
        combatant = GetComponent<DuelCombatant>();
    }

    void Update()
    {
        DuelManager duel = DuelManager.Instance;

        if (duel == null || !duel.AllowsCommit || combatant.HasCommitted)
        {
            return;
        }

        if (Mouse.current == null || Cursor.lockState != CursorLockMode.Locked)
        {
            return;
        }

        if (Mouse.current.leftButton.wasPressedThisFrame)
        {
            combatant.CommitFromAim();
        }
    }
}
