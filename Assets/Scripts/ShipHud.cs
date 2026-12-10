using UnityEngine;

// Draws the fuel bar, speed and messages with OnGUI (Unity's simple code-only UI, no Canvas needed).
public class ShipHud : MonoBehaviour
{
    [SerializeField] private Ship ship;

    private void OnGUI()
    {
        GUIStyle style = new GUIStyle(GUI.skin.label);
        style.fontSize = 22;
        style.fontStyle = FontStyle.Bold;

        // Fuel bar: dark background, then a coloured bar as wide as the fuel percentage.
        float percent = ship.Fuel / ship.Stats.MaxFuel;
        GUI.Label(new Rect(20, 15, 400, 30), ship.Stats.Name + "   FUEL " + Mathf.CeilToInt(ship.Fuel), style);
        GUI.color = new Color(0.1f, 0.1f, 0.15f);
        GUI.DrawTexture(new Rect(20, 50, 220, 16), Texture2D.whiteTexture);
        GUI.color = percent > 0.25f ? new Color(0.3f, 0.95f, 0.85f) : Color.red;
        GUI.DrawTexture(new Rect(20, 50, 220 * percent, 16), Texture2D.whiteTexture);
        GUI.color = Color.white;

        // Speed turns red when you would crash if you hit something now.
        Vector2 v = ship.Velocity;
        style.normal.textColor = ship.IsTooFast ? Color.red : Color.white;
        GUI.Label(new Rect(20, 75, 400, 30), "V " + v.y.ToString("0.0") + "   H " + v.x.ToString("0.0"), style);

        string message = "";
        if (ship.IsCrashed) message = "CRASHED!\npress R";
        else if (ship.IsLanded) message = "LANDED!\npress R for a new cave";
        else if (ship.IsEmpty) message = "OUT OF FUEL";

        style.normal.textColor = Color.white;
        style.fontSize = 44;
        style.alignment = TextAnchor.MiddleCenter;
        GUI.Label(new Rect(0, 0, Screen.width, Screen.height), message, style);
    }
}
