using UnityEngine;

namespace MonteHua
{
    internal sealed class Muestrario
    {
        static readonly (string name, float fps, int[] frames)[] previews =
        {
            ("Paso original", 6f, new[] {18, 19, 20, 21, 22, 23}),
            ("Carrera original", 12.5f, new[] {6, 7, 8, 9, 10, 11}),
            ("Estocada", 6f, new[] {1, 12, 13, 1}),
            ("Impacto y caída", 5f, new[] {16, 17, 2, 1}),
            ("Descanso", 2f, new[] {29, 0})
        };

        int preview = -1;
        double previewStart;

        internal void UpdatePreview(Dojo game, Controls keys, bool next)
        {
            if (game.State != Move.Idle || keys.Axis != 0 || keys.Jump || keys.Dash || keys.Punch || keys.Special)
            {
                preview = -1;
                return;
            }
            if (next)
            {
                preview = (preview + 1) % previews.Length;
                previewStart = game.Clock;
            }
        }

        internal int SpriteIndex(Dojo game)
        {
            if (preview < 0) return game.SpriteIndex();
            var clip = previews[preview];
            int frame = (int)((game.Clock - previewStart) * clip.fps) % clip.frames.Length;
            return clip.frames[frame];
        }

        static readonly (string key, string action)[] bindings =
        {
            ("A / D", "Caminar"),
            ("Shift", "Correr"),
            ("Espacio", "Saltar"),
            ("L", "Dash"),
            ("J", "Puño / palma"),
            ("K", "Empalizada"),
            ("I", "Vendaval"),
            ("Esc", "Omitir el vídeo"),
            ("Tab", "Ver otras poses"),
            ("F2", "Abrir reto")
        };

        static readonly Color ink = new Color(.10f, .075f, .13f, .94f);
        static readonly Color accent = new Color(1f, .71f, .76f);
        GUIStyle title, keycap, action, status;

        static void Fill(Rect rect, Color color)
        {
            GUI.color = color;
            GUI.DrawTexture(rect, Texture2D.whiteTexture);
            GUI.color = Color.white;
        }

        static GUIStyle Label(int size, Color color, bool bold, TextAnchor alignment)
        {
            var style = new GUIStyle(GUI.skin.label)
            {
                fontSize = size, alignment = alignment,
                fontStyle = bold ? FontStyle.Bold : FontStyle.Normal,
                padding = new RectOffset(), wordWrap = false
            };
            style.normal.textColor = color;
            return style;
        }

        internal void DrawControls(Dojo game)
        {
            if (title == null)
            {
                title = Label(23, Color.white, true, TextAnchor.MiddleLeft);
                keycap = Label(16, accent, true, TextAnchor.MiddleCenter);
                action = Label(19, Color.white, false, TextAnchor.MiddleLeft);
                status = Label(17, accent, false, TextAnchor.MiddleLeft);
            }

            const float x = 1128, y = 22, width = 258, row = 27;
            float footer = y + 50 + bindings.Length * row;
            Fill(new Rect(x, y, width, footer - y + 40), ink);
            Fill(new Rect(x, y, 4, 39), accent);
            GUI.Label(new Rect(x + 16, y + 4, width - 30, 33), "Controles", title);
            for (int i = 0; i < bindings.Length; i++)
            {
                float top = y + 43 + i * row;
                var cap = new Rect(x + 16, top + 2, 72, 23);
                Fill(cap, new Color(.27f, .20f, .28f));
                GUI.Label(cap, bindings[i].key, keycap);
                GUI.Label(new Rect(x + 96, top, width - 104, row), bindings[i].action, action);
            }
            Fill(new Rect(x + 16, footer, width - 32, 1), new Color(.42f, .33f, .41f));
            GUI.Label(new Rect(x + 16, footer + 3, width - 32, 32),
                preview >= 0 ? previews[preview].name : MovementName(game), status);
        }

        static string MovementName(Dojo game)
        {
            switch (game.State)
            {
                case Move.Walk: return "Caminando";
                case Move.Run: return "Corriendo";
                case Move.Jump: return game.SpriteIndex() == 4 ? "Caída" : "Salto";
                case Move.Land: return "Aterrizaje";
                case Move.Dash: return "Dash";
                case Move.Fist: return "Puño";
                case Move.Palm: return "Palma";
                case Move.Bloom: return "Floración";
                default: return "En reposo";
            }
        }
    }
}
