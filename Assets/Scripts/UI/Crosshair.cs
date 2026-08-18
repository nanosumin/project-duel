using UnityEngine;

public class Crosshair : MonoBehaviour
{
    [SerializeField] private float thickness = 2f;
    [SerializeField] private float length = 10f;
    [SerializeField] private float gap = 4f;
    [SerializeField] private Color color = Color.white;

    void OnGUI()
    {
        if (Cursor.lockState != CursorLockMode.Locked)
        {
            return;
        }

        float centerX = Screen.width * 0.5f;
        float centerY = Screen.height * 0.5f;

        Color previousColor = GUI.color;
        GUI.color = color;

        DrawLine(centerX - gap - length, centerY - thickness * 0.5f, length, thickness);
        DrawLine(centerX + gap, centerY - thickness * 0.5f, length, thickness);
        DrawLine(centerX - thickness * 0.5f, centerY - gap - length, thickness, length);
        DrawLine(centerX - thickness * 0.5f, centerY + gap, thickness, length);

        GUI.color = previousColor;
    }

    private static void DrawLine(float x, float y, float width, float height)
    {
        GUI.DrawTexture(new Rect(x, y, width, height), Texture2D.whiteTexture);
    }
}
