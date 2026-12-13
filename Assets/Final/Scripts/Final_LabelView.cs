using System.Collections.Generic;
using System.Reflection;
using UnityEngine;
using UnityEngine.InputSystem;

public class Final_LabelView : MonoBehaviour
{
    const BindingFlags Hidden = BindingFlags.NonPublic | BindingFlags.Instance;
    static readonly FieldInfo labelField = typeof(FinalLabel).GetField("label", Hidden);
    static readonly FieldInfo offsetField = typeof(FinalLabel).GetField("offset", Hidden);

    struct Tag { public string text; public Vector2 anchor; public float depth; }

    FinalLabel[] labels;
    readonly List<Tag> tags = new List<Tag>();
    readonly List<Rect> used = new List<Rect>();
    bool show = true;

    void Start()
    {
        labels = FindObjectsByType<FinalLabel>(FindObjectsSortMode.None);
        foreach (FinalLabel l in labels) l.enabled = false;
    }

    void Update()
    {
        if (Keyboard.current != null && Keyboard.current.lKey.wasPressedThisFrame) show = !show;
    }

    void OnGUI()
    {
        Camera cam = Camera.main;
        if (cam == null) return;

        var small = Style(14, Color.white);
        const string help = "WASD 걷기   클릭하고 둘러보기   Shift 뛰기   T 자동 산책   L 이름표";
        Vector2 hs = small.CalcSize(new GUIContent(help));
        var bar = new Rect(10f, Screen.height - hs.y - 12f, hs.x + 12f, hs.y + 6f);
        Fill(bar, new Color(0f, 0f, 0f, 0.65f));
        GUI.Label(bar, help, small);

        if (!show) return;

        tags.Clear();
        foreach (FinalLabel l in labels)
        {
            Vector3 p = cam.WorldToScreenPoint(l.transform.position + (Vector3)offsetField.GetValue(l));
            if (p.z < 0f || p.x < 0f || p.x > Screen.width || p.y < 0f || p.y > Screen.height) continue;
            tags.Add(new Tag { text = (string)labelField.GetValue(l), anchor = new Vector2(p.x, Screen.height - p.y), depth = p.z });
        }
        tags.Sort((a, b) => a.depth.CompareTo(b.depth));

        int font = Mathf.Clamp(Screen.height / 45, 13, 19);
        var style = Style(font, new Color(1f, 0.92f, 0.55f));
        used.Clear();
        used.Add(bar);
        foreach (Tag t in tags)
        {
            Vector2 size = style.CalcSize(new GUIContent(t.text)) + new Vector2(12f, 4f);
            var home = new Rect(t.anchor.x - size.x / 2f, t.anchor.y - size.y / 2f, size.x, size.y);
            home.x = Mathf.Clamp(home.x, 4f, Mathf.Max(4f, Screen.width - size.x - 4f));
            Rect r = FreeSpot(home);
            used.Add(r);

            float gap = r.center.y - t.anchor.y;
            if (Mathf.Abs(gap) > size.y * 0.7f)
            {
                float top = gap > 0f ? t.anchor.y : r.yMax, bottom = gap > 0f ? r.yMin : t.anchor.y;
                float x = Mathf.Clamp(t.anchor.x, r.xMin + 4f, r.xMax - 4f);
                Fill(new Rect(x, top, 1f, bottom - top), new Color(1f, 0.92f, 0.55f, 0.6f));
                Fill(new Rect(x - 2f, t.anchor.y - 2f, 5f, 5f), new Color(1f, 0.92f, 0.55f, 0.9f));
            }
            Fill(r, new Color(0f, 0f, 0f, 0.72f));
            GUI.Label(r, t.text, style);
        }
    }

    Rect FreeSpot(Rect home)
    {
        float step = home.height + 3f;
        for (int k = 0; k < 40; k++)
        {
            Rect r = home;
            r.y += (k % 2 == 1 ? -1f : 1f) * ((k + 1) / 2) * step;
            if (r.yMin < 0f || r.yMax > Screen.height) continue;
            bool free = true;
            foreach (Rect o in used) if (o.Overlaps(r)) { free = false; break; }
            if (free) return r;
        }
        return home;
    }

    static GUIStyle Style(int size, Color color)
    {
        var s = new GUIStyle(GUI.skin.label) { fontSize = size, fontStyle = FontStyle.Bold, alignment = TextAnchor.MiddleCenter, wordWrap = false };
        s.normal.textColor = color;
        s.hover.textColor = color;
        return s;
    }

    static void Fill(Rect r, Color c)
    {
        Color keep = GUI.color;
        GUI.color = c;
        GUI.DrawTexture(r, Texture2D.whiteTexture);
        GUI.color = keep;
    }
}
