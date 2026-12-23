using UnityEngine;

[RequireComponent(typeof(SpaceTrial))]
public class TrialHud : MonoBehaviour
{
    private static readonly Color Mint = new(0.32f, 1f, 0.82f);
    private static readonly Color Gold = new(1f, 0.78f, 0.35f);
    private static readonly Color Ink = new(0.032f, 0.055f, 0.115f, 0.96f);
    private static readonly Color Soft = new(0.73f, 0.8f, 0.92f);
    private static readonly Color White = Color.white;
    private static readonly Color[] Accents = { Mint, new(0.51f, 0.75f, 1f), Gold };
    private static readonly string[] Titles = { "Kapalı Devre", "Endless", "Time Attack" };
    private static readonly string[] Tips = {
        "Kesintisiz turlarda en iyi süreni geç.",
        "Küçülen halkaları kaçırmadan ilerle.",
        "30 saniyeyle başla. Her halka süre ekler."
    };

    private SpaceTrial race;
    private GUIStyle font;
    private int selection;
    private float w, h;

    private void Awake() => race = GetComponent<SpaceTrial>();

    private void Update()
    {
        if (race.State == RaceState.Menu)
        {
            if (Input.GetKeyDown(KeyCode.UpArrow)) selection = (selection + 2) % 3;
            if (Input.GetKeyDown(KeyCode.DownArrow)) selection = (selection + 1) % 3;
            for (int i = 0; i < 3; i++)
                if (Input.GetKeyDown(KeyCode.Alpha1 + i)) selection = i;

            if (Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.Alpha1 + selection))
                race.Play((RaceMode)selection);
        }
        else if (race.State != RaceState.Flying && Input.GetKeyDown(KeyCode.M)) race.Menu();
    }

    private static string Clock(double seconds)
    {
        int ms = (int)(seconds * 1000);
        return $"{ms / 60000:00}:{ms / 1000 % 60:00}.{ms % 1000:000}";
    }

    private static void Fill(Rect rect, Color color)
    {
        GUI.color = color;
        GUI.DrawTexture(rect, Texture2D.whiteTexture);
        GUI.color = White;
    }

    private void Text(Rect rect, string value, int size, Color color,
        TextAnchor align = TextAnchor.MiddleLeft, FontStyle style = FontStyle.Bold)
    {
        font.fontSize = size;
        font.fontStyle = style;
        font.alignment = align;
        font.normal.textColor = color;
        GUI.Label(rect, value, font);
    }

    private void OnGUI()
    {
        if (race.Records == null || Screen.height == 0 || Screen.width == 0) return;
        font ??= new GUIStyle(GUI.skin.label) { padding = new RectOffset(), wordWrap = false };
        var original = GUI.matrix;
        var tint = GUI.color;
        float scale = Mathf.Min(Screen.width / 1280f, Screen.height / 720f);
        w = Screen.width / scale;
        h = Screen.height / scale;
        GUI.matrix = Matrix4x4.Scale(new Vector3(scale, scale, 1));
        if (race.State == RaceState.Menu) Menu();
        else if (race.State == RaceState.Flying) Instruments();
        else Overlay();
        GUI.matrix = original;
        GUI.color = tint;
    }

    private string Best(RaceMode mode)
    {
        if (mode == RaceMode.Circuit)
            return race.Records.BestLap > 0 ? Clock(race.Records.BestLap) : "--:--.---";
        return $"{race.Records.Score(mode)} halka";
    }

    private void Menu()
    {
        float y = (h - 720) / 2;
        Fill(new Rect(0, 0, 472, h), Ink);
        Fill(new Rect(472, 0, 1, h), new Color(1, 1, 1, 0.2f));
        var matrix = GUI.matrix;
        GUIUtility.RotateAroundPivot(19, new Vector2(56, y + 92));
        for (int i = 0; i < 3; i++)
            Fill(new Rect(46 + 16 * i, y + 70, 11, 45), i == 2 ? White : Mint);
        GUI.matrix = matrix;
        Text(new Rect(107, y + 45, 332, 92), "ORBIT", 68, White, TextAnchor.MiddleLeft, FontStyle.BoldAndItalic);
        Text(new Rect(46, y + 130, 354, 22), "D R O N E     /     R A C I N G", 15, Mint);
        Text(new Rect(44, y + 204, 340, 24), "YARIŞ MODU SEÇ", 15, Soft);
        for (int i = 0; i < 3; i++)
        {
            var card = new Rect(42, y + 244 + i * 115, 388, 101);
            if (Event.current.type == EventType.MouseMove && card.Contains(Event.current.mousePosition))
                selection = i;
            bool focus = selection == i || card.Contains(Event.current.mousePosition);
            Color color = Accents[i];
            Fill(card, focus ? Color.Lerp(Ink, color, 0.16f) : new Color(0.095f, 0.14f, 0.23f));
            Fill(new Rect(card.x, card.y, focus ? 5 : 2, card.height), color);
            Text(new Rect(64, card.y + 11, 36, 32), $"0{i + 1}", 16, color);
            Text(new Rect(98, card.y + 9, 221, 36), Titles[i], 24, White);
            Text(new Rect(292, card.y + 11, 116, 32), Best((RaceMode)i), 15, color, TextAnchor.MiddleRight);
            Text(new Rect(64, card.y + 50, 357, 32), Tips[i], 16, Soft, TextAnchor.MiddleLeft, FontStyle.Normal);
            if (GUI.Button(card, GUIContent.none, GUIStyle.none))
            {
                selection = i;
                race.Play((RaceMode)i);
            }
        }
        Text(new Rect(44, y + 613, 408, 26), "1 / 2 / 3    Hızlı başlat      ENTER    Seç", 15, Soft);
        Fill(new Rect(w - 253, 30, 221, 40), Ink);
        Fill(new Rect(w - 235, 46, 8, 8), Mint);
        Text(new Rect(w - 214, 30, 176, 40), "ORBIT   /   UZAY LİMANI", 14, White);
        var bar = new Rect((w + 472 - 600) / 2, h - 78, 600, 44);
        Fill(bar, Ink);
        Text(bar, "WASD   Hareket      Q / E   Dönüş      Space / Shift   İrtifa", 16, White, TextAnchor.MiddleCenter);
    }

    private void Instruments()
    {
        bool circuit = race.Mode == RaceMode.Circuit;
        bool timed = race.Mode == RaceMode.TimeAttack;
        Color accent = timed && race.Seconds < 6 ? new Color(1, 0.45f, 0.4f) : Accents[(int)race.Mode];
        Fill(new Rect(26, 24, 272, 114), Ink);
        Fill(new Rect(26, 24, 4, 114), accent);
        string title = circuit ? $"KAPALI DEVRE    /    TUR {race.Lap:00}" : timed ? "TIME ATTACK" : "ENDLESS";
        Text(new Rect(46, 34, 244, 23), title, 15, accent);
        Text(new Rect(44, 54, 248, 48), Clock(race.Seconds), 36, White);
        Text(new Rect(46, 100, 240, 26), "Rekor    " + Best(race.Mode), 16, Soft);

        Fill(new Rect(w - 264, 24, 238, 87), Ink);
        string gates = circuit ? $"HEDEF    {race.Passed % race.Total + 1:00} / {race.Total}" : $"HALKA    {race.Passed}";
        Text(new Rect(w - 244, 34, 196, 30), gates, 19, White);
        Vector3 offset = race.ToGate;
        float angle = Mathf.Atan2(offset.x, offset.z) * Mathf.Rad2Deg;
        string direction = Mathf.Abs(angle) < 6 ? "İleri" : (angle > 0 ? "Sağ " : "Sol ") + $"{Mathf.Abs(angle):0}°";
        Text(new Rect(w - 244, 66, 200, 30), $"{direction}    /    {offset.magnitude:0} m", 17, accent);

        if (race.LastLap > 0)
        {
            Fill(new Rect(26, 141, 272, 38), Ink);
            Text(new Rect(46, 141, 240, 38), $"Son tur    {Clock(race.LastLap)}", 16, White);
        }

        string message = null;
        Color feedback = Mint;
        if (race.NewRecord) message = "YENİ TUR REKORU";
        else if (race.Delta is double delta)
        {
            feedback = delta <= 0 ? Mint : Gold;
            message = $"Ara fark    {delta:+0.000;-0.000;0.000} sn";
        }
        else if (timed && race.Bonus > 0) message = $"Son halka    +{race.Bonus:0.00} sn";
        if (message != null)
        {
            var split = new Rect(w / 2 - 127, 24, 254, 43);
            Fill(split, Ink);
            Text(split, message, 18, feedback, TextAnchor.MiddleCenter);
        }

        string hint = race.Missed ? (race.Mode == RaceMode.Endless ? "Hemen geri dön!" : "Geri dön ve halkadan önden geç.") :
            !race.Started ? (circuit ? "İlk halkadan geçince tur başlar." : "Hareket edince süre başlar.") :
            circuit && race.Passed % race.Total == 0 ? "Altın halka    /    Yeni tur" : null;
        if (hint != null)
        {
            var cue = new Rect(w / 2 - 207, h - 74, 414, 43);
            Fill(cue, Ink);
            Text(cue, hint, 17, race.Missed ? Gold : White, TextAnchor.MiddleCenter);
        }
        var speed = new Rect(26, h - 74, 144, 43);
        Fill(speed, Ink);
        Text(speed, $"{race.Speed * 3.6f:0} km/sa", 21, White, TextAnchor.MiddleCenter);
        var keys = new Rect(w - 300, h - 74, 274, 43);
        Fill(keys, Ink);
        Text(keys, "R   Yeniden başla     Esc   Duraklat", 15, Soft, TextAnchor.MiddleCenter);
    }

    private bool ActionButton(float y, string caption, Color color)
    {
        var rect = new Rect(w / 2 - 185, y, 370, 52);
        Fill(rect, rect.Contains(Event.current.mousePosition) ? White : color);
        Text(rect, caption, 17, Ink, TextAnchor.MiddleCenter);
        return GUI.Button(rect, GUIContent.none, GUIStyle.none);
    }

    private void Overlay()
    {
        bool paused = race.State == RaceState.Paused;
        float top = h / 2 - 194;
        Fill(new Rect(0, 0, w, h), new Color(0, 0, 0.06f, 0.5f));
        Fill(new Rect(w / 2 - 230, top, 460, 388), Ink);
        Fill(new Rect(w / 2 - 230, top, 460, 4), Accents[(int)race.Mode]);
        string title = paused ? "Duraklatıldı" : race.Mode == RaceMode.TimeAttack ? "Süre doldu" : "Halka kaçtı";
        Text(new Rect(0, top + 29, w, 55), title, 34, White, TextAnchor.MiddleCenter);
        string result = paused ? Titles[(int)race.Mode] :
            $"{race.Passed} halka    /    " + (race.NewRecord ? "Yeni rekor!" : "Rekor   " + Best(race.Mode));
        Text(new Rect(0, top + 90, w, 33), result, 19, Mint, TextAnchor.MiddleCenter);
        if (paused && ActionButton(top + 157, "ESC     Devam et", Mint)) race.Pause();
        if (ActionButton(top + 222, "R     Yeniden başla", paused ? Soft : Mint)) race.Restart();
        if (ActionButton(top + 287, "M     Ana menü", Soft)) race.Menu();
    }
}