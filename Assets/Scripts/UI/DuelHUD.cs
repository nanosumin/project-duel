using UnityEngine;

public class DuelHUD : MonoBehaviour
{
    [SerializeField] private Color playerColor = new Color(0.3f, 0.8f, 1f);
    [SerializeField] private Color opponentColor = new Color(1f, 0.4f, 0.3f);

    private GUIStyle centerStyle;
    private GUIStyle labelStyle;

    void OnGUI()
    {
        DuelManager duel = DuelManager.Instance;
        if (duel == null || duel.Player == null || duel.Opponent == null)
        {
            return;
        }

        EnsureStyles();

        DrawPhaseBanner(duel);
        DrawHealthBar(new Rect(40f, Screen.height - 70f, 260f, 22f), duel.Player, playerColor);
        DrawHealthBar(new Rect(Screen.width - 300f, Screen.height - 70f, 260f, 22f), duel.Opponent, opponentColor);
        DrawHint(duel);
    }

    private void DrawPhaseBanner(DuelManager duel)
    {
        string timer = duel.PhaseTimeRemaining > 0.05f ? $"  {duel.PhaseTimeRemaining:0.0}s" : "";
        GUI.Label(new Rect(0f, 30f, Screen.width, 40f), duel.StatusMessage + timer, centerStyle);

        if (duel.Phase != DuelPhase.MatchResult)
        {
            GUI.Label(new Rect(0f, 70f, Screen.width, 24f), $"Round {duel.RoundNumber}", labelStyle);
        }
    }

    private void DrawHealthBar(Rect rect, DuelCombatant combatant, Color color)
    {
        float ratio = combatant.Health.MaxHealth <= 0f ? 0f : combatant.Health.CurrentHealth / combatant.Health.MaxHealth;

        Color previous = GUI.color;

        GUI.color = new Color(0f, 0f, 0f, 0.5f);
        GUI.DrawTexture(rect, Texture2D.whiteTexture);

        GUI.color = color;
        GUI.DrawTexture(new Rect(rect.x, rect.y, rect.width * ratio, rect.height), Texture2D.whiteTexture);

        GUI.color = previous;
        GUI.Label(new Rect(rect.x, rect.y - 22f, rect.width, 20f), $"{combatant.DisplayName}  {combatant.Health.CurrentHealth:0}", labelStyle);
    }

    private void DrawHint(DuelManager duel)
    {
        string hint = duel.Phase switch
        {
            DuelPhase.Predict => duel.Player.HasCommitted ? "Locked in. Waiting..." : "Left click to lock your shot",
            DuelPhase.Move => "WASD to dodge",
            _ => ""
        };

        if (hint.Length > 0)
        {
            GUI.Label(new Rect(0f, Screen.height - 120f, Screen.width, 24f), hint, labelStyle);
        }
    }

    private void EnsureStyles()
    {
        if (centerStyle != null)
        {
            return;
        }

        centerStyle = new GUIStyle(GUI.skin.label)
        {
            alignment = TextAnchor.MiddleCenter,
            fontSize = 28,
            fontStyle = FontStyle.Bold
        };

        labelStyle = new GUIStyle(GUI.skin.label)
        {
            alignment = TextAnchor.MiddleCenter,
            fontSize = 16
        };
    }
}
