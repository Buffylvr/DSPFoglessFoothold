using UnityEngine;

namespace FoglessFoothold
{
    /// <summary>
    /// A notice at the top of the new-game screen (star map / galaxy select, and the Dark Fog settings on top of it)
    /// saying the mod is on and what it does to the game about to be created.
    /// </summary>
    internal static class Banner
    {
        private static GUIStyle box, title, line, button;
        private static Texture2D fill;

        public static void Draw()
        {
            UIRoot root = UIRoot.instance;
            if (root == null || root.galaxySelect == null || !root.galaxySelect.active) return;
            Ensure();

            float hours = Plugin.ProtectMinutes.Value / 60f;
            string head = L.T("Fogless Foothold is on", "Fogless Foothold 已启用");
            bool system = Plugin.Area.Value == ProtectArea.StartingSystem;
            var lines = new System.Collections.Generic.List<string>();
            if (!system)
            {
                lines.Add(L.T("No Dark Fog bases on your starting planet when the game starts.",
                              "开局时，起始星球上不会有黑雾基地。"));
                if (hours > 0)
                    lines.Add(L.T($"For the first {hours:0.#} hours of game time, Dark Fog relays won't land on your starting planet unless a Holo Beacon summons them.",
                                  $"游戏时间的前 {hours:0.#} 小时内，黑雾中继站不会降落在起始星球上，除非被全息信标召唤。"));
                lines.Add(L.T("Other planets and space attacks are unchanged.", "其他星球和太空袭击不受影响。"));
            }
            else
            {
                lines.Add(L.T("No Dark Fog bases on any planet in your starting system when the game starts. The space hives stay.",
                              "开局时，起始星系内的所有星球上都不会有黑雾基地。太空巢穴保留。"));
                if (hours > 0)
                    lines.Add(L.T($"For the first {hours:0.#} hours of game time, Dark Fog relays won't land on any planet in your starting system unless a Holo Beacon summons them.",
                                  $"游戏时间的前 {hours:0.#} 小时内，黑雾中继站不会降落在起始星系内的任何星球上，除非被全息信标召唤。"));
                lines.Add(L.T("Other star systems and space attacks are unchanged.", "其他星系和太空袭击不受影响。"));
            }
            lines.Add(L.T("To play without it, disable Fogless Foothold in your mod manager.",
                          "如需原版体验，请在模组管理器中禁用 Fogless Foothold。"));
            string note = L.Note;

            float scale = Mathf.Max(1f, Screen.height / 1080f);
            float w = Mathf.Min(Screen.width - 40f, 560f * scale);
            float pad = 12f * scale, textW = w - 2 * pad;
            title.fontSize = Mathf.RoundToInt(18 * scale);
            line.fontSize = Mathf.RoundToInt(14 * scale);

            // explicit heights from CalcHeight + margin: GUILayout under-measures wrapped text (cut-off banners)
            float btnH = 30f * scale, btnGap = 8f * scale;
            button.fontSize = Mathf.RoundToInt(14 * scale);
            float h = pad * 2 + title.CalcHeight(new GUIContent(head), textW) + 4 * scale + btnH + btnGap;
            var heights = new float[lines.Count];
            for (int i = 0; i < lines.Count; i++) { heights[i] = line.CalcHeight(new GUIContent("• " + lines[i]), textW) + 2 * scale; h += heights[i]; }
            float noteH = note.Length > 0 ? line.CalcHeight(new GUIContent(note), textW) + 2 * scale : 0f;
            h += noteH;

            var r = new Rect(Screen.width - w - 16f * scale, 16f * scale, w, h); // top right corner
            GUI.Box(r, GUIContent.none, box);
            float y = r.y + pad;
            float th = title.CalcHeight(new GUIContent(head), textW) + 4 * scale;
            GUI.Label(new Rect(r.x + pad, y, textW, th), head, title);
            y += th;
            float bw = (textW - btnGap) / 2f;
            bool pickPlanet = GUI.Toggle(new Rect(r.x + pad, y, bw, btnH), !system, L.T("Starting planet", "起始星球"), button);
            bool pickSystem = GUI.Toggle(new Rect(r.x + pad + bw + btnGap, y, bw, btnH), system, L.T("Whole starting system", "整个起始星系"), button);
            if (pickSystem && !system) Plugin.Area.Value = ProtectArea.StartingSystem;
            else if (pickPlanet && system) Plugin.Area.Value = ProtectArea.StartingPlanet;
            y += btnH + btnGap;
            for (int i = 0; i < lines.Count; i++) { GUI.Label(new Rect(r.x + pad, y, textW, heights[i]), "• " + lines[i], line); y += heights[i]; }
            if (noteH > 0) GUI.Label(new Rect(r.x + pad, y, textW, noteH), note, line);
        }

        private static void Ensure()
        {
            if (box != null && fill != null) return;
            fill = new Texture2D(1, 1) { hideFlags = HideFlags.HideAndDontSave };
            fill.SetPixel(0, 0, new Color(0.04f, 0.07f, 0.10f, 0.90f));
            fill.Apply();
            box = new GUIStyle(GUI.skin.box);
            box.normal.background = fill;
            title = new GUIStyle(GUI.skin.label) { fontStyle = FontStyle.Bold, wordWrap = true, alignment = TextAnchor.UpperLeft };
            title.normal.textColor = new Color(0.38f, 0.84f, 1f, 1f);
            line = new GUIStyle(GUI.skin.label) { wordWrap = true, alignment = TextAnchor.UpperLeft };
            line.normal.textColor = new Color(0.86f, 0.92f, 0.96f, 1f);
            button = new GUIStyle(GUI.skin.button) { wordWrap = true };
            button.onNormal.textColor = button.onHover.textColor = new Color(0.38f, 0.84f, 1f, 1f);
        }
    }
}
