using UnityEngine;

[RequireComponent(typeof(SpaceTrial))]
public class TrialHud : MonoBehaviour
{
    private SpaceTrial trial;
    private GUIStyle text;
    private static readonly Color Mint = new Color(0.28f, 1f, 0.84f);
    private static readonly Color Gold = new Color(1f, 0.76f, 0.28f);

    private void Awake() => trial = GetComponent<SpaceTrial>();

    private static string Clock(double value)
    {
        int ms = (int)(value * 1000);
        return $"{ms / 60000:00}:{ms / 1000 % 60:00}.{ms % 1000:000}";
    }

    private static void Panel(Rect area, Color accent)
    {
        GUI.color = new Color(0.025f, 0.05f, 0.12f, 0.9f);
        GUI.DrawTexture(area, Texture2D.whiteTexture);
        GUI.color = accent;
        GUI.DrawTexture(new Rect(area.x, area.y, 4, area.height), Texture2D.whiteTexture);
        GUI.color = Color.white;
    }

    private void Label(Rect area, string value, int size, Color color, TextAnchor anchor)
    {
        text.alignment = anchor;
        text.fontSize = size;
        text.normal.textColor = color;
        GUI.Label(area, value, text);
    }

    private void OnGUI()
    {
        if (Event.current.type != EventType.Repaint || !trial.enabled) return;
        text ??= new GUIStyle(GUI.skin.label) { fontStyle = FontStyle.Bold };
        Matrix4x4 original = GUI.matrix;
        Color tint = GUI.color;
        float scale = Mathf.Min(Screen.width / 1280f, Screen.height / 720f);
        GUI.matrix = Matrix4x4.Scale(new Vector3(scale, scale, 1));
        float w = Screen.width / scale, h = Screen.height / scale;
        Color accent = trial.Finished || trial.Passed == trial.Total - 1 ? Gold : Mint;

        Panel(new Rect(26, 24, 206, 76), accent);
        Label(new Rect(44, 29, 175, 25), trial.Finished ? "BİTİŞ" : "ORBIT   /   01", 14, accent, TextAnchor.MiddleLeft);
        Label(new Rect(42, 48, 180, 46), Clock(trial.Seconds), 31, Color.white, TextAnchor.MiddleLeft);
        Panel(new Rect(w - 208, 24, 182, 50), accent);
        Label(new Rect(w - 204, 24, 178, 50), $"HALKA    {trial.Passed:00} / {trial.Total:00}", 18, Color.white, TextAnchor.MiddleCenter);
        string hint = trial.Finished ? $"TUR TAMAMLANDI     /     En iyi   {Clock(trial.Best)}     /     R   Tekrar" :
            trial.Missed ? "Halkayı kaçırdın. Geri dön ve önden geç.     /     R   Yeniden başlat" :
            trial.Seconds == 0 ? "WASD   Hareket      Q / E   Dönüş      Space / Shift   İrtifa      R   Yeniden başlat" :
            trial.Passed == trial.Total - 1 ? "Altın halkadan geç     /     R   Yeniden başlat" : "R   Yeniden başlat";
        float width = trial.Seconds == 0 || trial.Missed || trial.Finished ? 696 : trial.Passed == trial.Total - 1 ? 396 : 200;
        Rect bar = new Rect((w - width) * 0.5f, h - 68, width, 42);
        Panel(bar, accent);
        Label(bar, hint, 16, Color.white, TextAnchor.MiddleCenter);
        GUI.matrix = original;
        GUI.color = tint;
    }
}