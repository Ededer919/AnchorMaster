using UnityEngine;

namespace AnchorMaster.Workshop
{
    public partial class AnchorPuzzleGame
    {
        Font hudFont;
        Font levelSelectFont;
        bool showLevelSelect;
        Vector2 levelSelectScroll;
        Sprite levelSelectBackground;

        void GetHudLayout(out float scale, out Vector2 offset)
        {
            scale = Mathf.Min(Screen.width / 1440f, Screen.height / 900f);
            offset = new Vector2((Screen.width - 1440f * scale) * .5f,
                (Screen.height - 900f * scale) * .5f);
        }

        void OnGUI()
        {
            if (hudFont == null) hudFont = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            GetHudLayout(out float scale, out Vector2 offset);
            var oldMatrix = GUI.matrix;
            GUI.matrix = Matrix4x4.TRS(offset, Quaternion.identity, new Vector3(scale, scale, 1));
            GUI.depth = 0;
            DrawHeader();
            DrawLeftPanel();
            DrawRightPanel();
            DrawFooter();
            if (CurrentPhase == Phase.Result) DrawResult();
            if (showLevelSelect) DrawLevelSelectOverlay();
            GUI.matrix = oldMatrix;
        }

        void DrawHeader()
        {
            Box(new Rect(0, 0, 1440, 104), new Color(.035f, .065f, .09f));
            Label(new Rect(24, 13, 340, 44), "锚固实验室", 30, new Color(.90f, .96f, .98f), true);
            Label(new Rect(25, 59, 360, 23), "ANCHOR LAB   /   结构防灾挑战", 13, new Color(.50f, .68f, .72f));
            Label(new Rect(390, 15, 650, 34), Level.title, 23, Color.white, true);
            Label(new Rect(391, 54, 660, 27), Level.briefing.Replace("基岩", "地面"), 14, new Color(.68f, .78f, .79f));
            if (GUI.Button(new Rect(1075, 29, 285, 48),
                $"选择关卡   {LevelIndex + 1:00} / {Mathf.Max(1, LevelCount):00}   ▾",
                Style(14, new Color(.90f, .95f, .95f), new Color(.11f, .19f, .23f), true)))
                showLevelSelect = true;
        }

        void DrawLevelSelectOverlay()
        {
            if (levelSelectBackground == null)
                levelSelectBackground = Resources.Load<Sprite>("UI/Sprites/Objects/levelbackground");

            Box(new Rect(0, 0, 1440, 900), new Color(.015f, .035f, .06f, .72f));
            if (levelSelectBackground != null)
            {
                var oldColor = GUI.color;
                GUI.color = new Color(1, 1, 1, .35f);
                GUI.DrawTexture(new Rect(0, 0, 1440, 900), levelSelectBackground.texture,
                    ScaleMode.ScaleAndCrop, true);
                GUI.color = oldColor;
            }

            Box(new Rect(144, 94, 1152, 712), new Color(.025f, .055f, .075f, .92f));
            LevelSelectLabel(new Rect(190, 122, 720, 46), "选择关卡", 30, Color.white, true);
            LevelSelectLabel(new Rect(192, 168, 780, 25), "选择一张关卡卡片，继续你的锚固挑战。", 14, new Color(.65f, .78f, .80f));
            if (GUI.Button(new Rect(1200, 117, 60, 44), "关闭", LevelSelectStyle(13, Color.white, new Color(.16f, .24f, .28f))))
                showLevelSelect = false;

            int count = Mathf.Max(1, LevelCount);
            int columns = Mathf.Min(3, count);
            int rows = Mathf.CeilToInt(count / (float)columns);
            const float cardWidth = 260;
            const float cardHeight = 220;
            const float gapX = 26;
            const float gapY = 18;
            float contentHeight = rows * cardHeight + (rows - 1) * gapY;
            var viewport = new Rect(170, 214, 1100, 548);
            var content = new Rect(0, 0, viewport.width, Mathf.Max(viewport.height, contentHeight));
            levelSelectScroll = GUI.BeginScrollView(viewport, levelSelectScroll, content, false, contentHeight > viewport.height);

            for (int i = 0; i < count; i++)
            {
                int row = i / columns;
                int column = i % columns;
                int itemsInRow = Mathf.Min(columns, count - row * columns);
                float rowWidth = itemsInRow * cardWidth + (itemsInRow - 1) * gapX;
                float startX = (viewport.width - rowWidth) * .5f;
                var cardRect = new Rect(startX + column * (cardWidth + gapX),
                    row * (cardHeight + gapY), cardWidth, cardHeight);
                bool selected = i == LevelIndex;
                Box(cardRect, selected ? new Color(.10f, .35f, .39f, .98f) : new Color(.08f, .13f, .17f, .96f));

                var imageRect = new Rect(cardRect.x + 8, cardRect.y + 8, cardRect.width - 16, 146);
                if (levelSelectBackground != null)
                {
                    var oldColor = GUI.color;
                    GUI.color = selected ? Color.white : new Color(.78f, .84f, .9f, 1);
                    GUI.DrawTexture(imageRect, levelSelectBackground.texture, ScaleMode.ScaleAndCrop, true);
                    GUI.color = oldColor;
                }
                Box(imageRect, new Color(.015f, .035f, .06f, selected ? .22f : .38f));
                LevelSelectLabel(new Rect(imageRect.x + 12, imageRect.y + 8, 82, 52),
                    (i + 1).ToString("00"), 38, Color.white, true);

                string title = i < workshopLevels.Length && workshopLevels[i] != null
                    ? WorkshopText.Simplify(workshopLevels[i].title) : $"第 {i + 1} 关";
                Box(new Rect(cardRect.x + 8, cardRect.y + 162, cardRect.width - 16, 48),
                    selected ? new Color(.045f, .23f, .25f, .98f) : new Color(.035f, .065f, .085f, .98f));
                LevelSelectLabel(new Rect(cardRect.x + 20, cardRect.y + 169, cardRect.width - 40, 34), title,
                    18, selected ? new Color(.75f, .98f, .91f) : Color.white, true);

                if (GUI.Button(cardRect, GUIContent.none, GUIStyle.none))
                {
                    Initialize(i);
                    showLevelSelect = false;
                }
            }
            GUI.EndScrollView();
        }

        GUIStyle LevelSelectStyle(int size, Color color, Color background, bool bold = false)
        {
            var style = Style(size, color, background, bold);
            style.font = GetLevelSelectFont();
            return style;
        }

        void LevelSelectLabel(Rect rect, string text, int size, Color color, bool bold = false)
        {
            GUI.Label(rect, WorkshopText.Simplify(text), new GUIStyle(GUI.skin.label)
            {
                font = GetLevelSelectFont(),
                fontSize = size,
                fontStyle = bold ? FontStyle.Bold : FontStyle.Normal,
                alignment = TextAnchor.MiddleCenter,
                wordWrap = true,
                normal = { textColor = color },
                clipping = TextClipping.Clip
            });
        }

        Font GetLevelSelectFont()
        {
            if (levelSelectFont == null)
                levelSelectFont = Font.CreateDynamicFontFromOSFont(
                    new[] { "Microsoft YaHei UI", "Microsoft YaHei", "Segoe UI" }, 32);
            return levelSelectFont != null ? levelSelectFont : hudFont;
        }

        void DrawLeftPanel()
        {
            Box(new Rect(20, 124, 290, 684), new Color(.055f, .09f, .12f));
            Label(new Rect(39, 141, 250, 25), "材料与锚固", 18, Color.white, true);
            Label(new Rect(40, 172, 245, 25), $"锚点余量   {Level.anchors - UsedAnchors} / {Level.anchors}", 14,
                UsedAnchors >= Level.anchors ? new Color(1, .63f, .38f) : new Color(.48f, .84f, .82f), true);
            Label(new Rect(40, 204, 238, 34), "选择工具后，在场地中放置或选择。", 12, new Color(.55f, .70f, .72f));

            var rows = new[]
            {
                (WorkshopTool.Move, "移动部件", "拖动自建部件"),
                (WorkshopTool.Wood, "木板", "轻便 · 普通强度"),
                (WorkshopTool.Steel, "钢梁", "较重 · 强化连接"),
                (WorkshopTool.Stone, "石块", "配重 · 低迎风面"),
                (WorkshopTool.GroundAnchor, "地锚", "固定底层至地面"),
                (WorkshopTool.Reinforce, "结构锚", "强化两部件连接"),
                (WorkshopTool.Erase, "回收／拆锚", "选择部件或锚点")
            };
            for (int i = 0; i < rows.Length; i++)
            {
                var row = rows[i]; var rect = new Rect(38, 246 + i * 65, 252, 54);
                if (row.Item1 == WorkshopTool.Wood || row.Item1 == WorkshopTool.Steel || row.Item1 == WorkshopTool.Stone)
                {
                    var kind = row.Item1 == WorkshopTool.Wood ? MaterialKind.Wood : row.Item1 == WorkshopTool.Steel ? MaterialKind.Steel : MaterialKind.Stone;
                    Label(new Rect(rect.xMax - 64, rect.y + 3, 58, 22), $"× {Remaining(kind)}", 14, Remaining(kind) > 0 ? Color.white : new Color(.48f, .53f, .55f), true);
                }
                bool chosen = tool == row.Item1;
                string title = row.Item1 == WorkshopTool.GroundAnchor || row.Item1 == WorkshopTool.Reinforce
                    ? row.Item2 + $"   {Level.anchors - UsedAnchors}/{Level.anchors}" : row.Item2;
                string mass = row.Item1 == WorkshopTool.Wood ? $"{WorkshopMaterial.Mass(MaterialKind.Wood):0.##} kg"
                    : row.Item1 == WorkshopTool.Steel ? $"{WorkshopMaterial.Mass(MaterialKind.Steel):0.##} kg"
                    : row.Item1 == WorkshopTool.Stone ? $"{WorkshopMaterial.Mass(MaterialKind.Stone):0.##} kg" : null;
                if (mass != null) row.Item3 = mass + " · " + row.Item3;
                if (GUI.Button(rect, title + "\n" + row.Item3, Style(14, chosen ? Color.white : new Color(.77f, .84f, .84f), chosen ? new Color(.06f, .40f, .42f) : new Color(.11f, .16f, .18f), chosen)))
                { tool = row.Item1; selectedEndpoint = null; }
            }
                if (GUI.Button(new Rect(39, 714, 120, 40), "撤销  Z", Style(14, Color.white, new Color(.13f, .20f, .22f)))) Undo();
            if (GUI.Button(new Rect(169, 714, 120, 40), "提示", Style(14, Color.white, new Color(.13f, .20f, .22f)))) showHint = !showHint;
            if (showHint)
            {
                Box(new Rect(39, 761, 250, 40), new Color(.09f, .16f, .17f));
                Label(new Rect(48, 766, 234, 32), Level.hint, 11, new Color(.69f, .81f, .79f));
            }
        }

        void DrawRightPanel()
        {
            Box(new Rect(1140, 124, 280, 684), new Color(.055f, .09f, .12f));
            Label(new Rect(1160, 143, 240, 26), "风暴预报", 18, Color.white, true);
            DrawWindArrow(new Rect(1161, 184, 232, 70), Level.reversingWind);
            Label(new Rect(1160, 256, 242, 24), Level.reversingWind ? "前半程 →　后半程 ←" : "持续单向风", 13, new Color(.90f, .69f, .40f), true);
            Label(new Rect(1160, 284, 244, 38), $"风力 {Level.windForce:0}    持续 {Level.duration:0} 秒", 13, new Color(.67f, .76f, .77f));
            Label(new Rect(1160, 322, 244, 23), "风暴进程", 12, new Color(.54f, .67f, .69f));
            Box(new Rect(1161, 348, 232, 4), new Color(.25f, .33f, .34f));
            if (Level.reversingWind) Box(new Rect(1274, 344, 2, 12), new Color(.95f, .71f, .39f));
            Label(new Rect(1160, 376, 240, 27), "连接强度", 14, Color.white, true);
            Legend(new Rect(1160, 407, 240, 20), new Color(.50f, .62f, .65f), "普通连接 · 可能断裂");
            Legend(new Rect(1160, 433, 240, 20), new Color(.25f, .8f, 1), "结构锚 · 高承载");
            Legend(new Rect(1160, 459, 240, 20), new Color(.7f, .48f, 1), "地锚 · 固定地面");
            Label(new Rect(1160, 506, 240, 25), "本次测试", 14, Color.white, true);
            Label(new Rect(1160, 535, 245, 26), $"断裂连接   {BrokenConnections}", 14, BrokenConnections == 0 ? new Color(.46f, .83f, .63f) : new Color(1, .55f, .42f));
            Label(new Rect(1160, 570, 242, 75), Feedback, 12, new Color(.69f, .79f, .79f));
            if (CurrentPhase == Phase.Build)
            {
                if (GUI.Button(new Rect(1159, 678, 242, 54), "测试风暴   SPACE", Style(17, Color.white, new Color(.08f, .48f, .47f), true))) StartTrial();
                Label(new Rect(1162, 744, 235, 38), "风暴结束后可回到当前方案继续调整。", 11, new Color(.50f, .66f, .67f));
            }
            else if (CurrentPhase == Phase.Storm)
            {
                Label(new Rect(1160, 680, 235, 28), $"风暴中   {Mathf.Min(elapsed, Level.duration):0.0} / {Level.duration:0}s", 16, new Color(1, .72f, .42f), true);
                if (GUI.Button(new Rect(1159, 724, 242, 46), "停止测试并调整", Style(14, Color.white, new Color(.35f, .23f, .19f)))) { CurrentPhase = Phase.Result; Finish(false); }
            }
        }

        void DrawFooter()
        {
            Box(new Rect(330, 807, 810, 58), new Color(.055f, .09f, .12f));
            Label(new Rect(350, 817, 774, 36), Feedback, 13, new Color(.74f, .83f, .82f));
            Label(new Rect(24, 866, 900, 24), "ANCHOR LAB    ·    图标素材沿用项目图片，其余物理线条由 Unity 基本图形绘制", 10, new Color(.32f, .45f, .48f));
            if (GUI.Button(new Rect(1272, 818, 128, 38), "重置方案", Style(12, new Color(.8f, .86f, .85f), new Color(.12f, .17f, .19f)))) ResetBlueprint();
        }

        void DrawResult()
        {
            Box(new Rect(330, 247, 810, 380), new Color(.025f, .05f, .07f, .97f));
            Label(new Rect(390, 285, 690, 55), Won ? "防线守住了" : "这次防线失效", 32, Won ? new Color(.45f, .9f, .69f) : new Color(1, .62f, .42f), true);
            Label(new Rect(392, 352, 680, 90), Feedback, 17, new Color(.82f, .88f, .87f));
            if (Won) Label(new Rect(394, 439, 680, 44), "首次断裂：" + (firstBreak ?? "无") + $"     锚点 {UsedAnchors}/{Level.anchors}", 14, new Color(.71f, .80f, .79f));
            else Label(new Rect(394, 439, 680, 60), "方案已保留，修改一条受力路径后再试。", 14, new Color(.71f, .80f, .79f));
            if (GUI.Button(new Rect(393, 520, 270, 54), "保留方案并调整", Style(17, Color.white, new Color(.08f, .42f, .43f), true))) ReturnToBuild();
            if (GUI.Button(new Rect(682, 520, 180, 54), "重玩本关", Style(15, Color.white, new Color(.13f, .20f, .22f)))) ResetBlueprint();
            if (GUI.Button(new Rect(881, 520, 190, 54), LevelIndex < LevelCount - 1 ? "下一关" : "再挑战", Style(15, Color.white, new Color(.13f, .20f, .22f)))) Initialize((LevelIndex + 1) % Mathf.Max(1, LevelCount));
        }

        void DrawWindArrow(Rect rect, bool reversal)
        {
            Label(new Rect(rect.x, rect.y, rect.width, rect.height), reversal ? "←  风向反转  →" : "←  持续强风  →", 19, new Color(.95f, .70f, .39f), true);
            Box(new Rect(rect.x + 10, rect.yMax - 8, rect.width - 20, 2), new Color(.35f, .25f, .17f));
        }

        void Legend(Rect rect, Color color, string text)
        {
            Box(new Rect(rect.x, rect.y + 4, 13, 13), color);
            Label(new Rect(rect.x + 22, rect.y, rect.width - 22, 20), text, 12, new Color(.69f, .78f, .78f));
        }

        GUIStyle Style(int size, Color color, Color background, bool bold = false)
        {
            return new GUIStyle(GUI.skin.button) { font = hudFont, fontSize = size, fontStyle = bold ? FontStyle.Bold : FontStyle.Normal,
                alignment = TextAnchor.MiddleCenter, wordWrap = true, normal = { textColor = color, background = SolidTexture(background) },
                hover = { textColor = Color.white, background = SolidTexture(new Color(background.r + .04f, background.g + .05f, background.b + .05f)) },
                active = { textColor = Color.white, background = SolidTexture(background * .8f) } };
        }

        readonly System.Collections.Generic.Dictionary<int, Texture2D> styleTextures = new System.Collections.Generic.Dictionary<int, Texture2D>();
        Texture2D SolidTexture(Color color)
        {
            int key = color.GetHashCode();
            if (styleTextures.TryGetValue(key, out var texture)) return texture;
            texture = new Texture2D(1, 1); texture.SetPixel(0, 0, color); texture.Apply(); styleTextures.Add(key, texture); return texture;
        }

        void Box(Rect rect, Color color)
        {
            var old = GUI.color; GUI.color = color; GUI.DrawTexture(rect, Texture2D.whiteTexture); GUI.color = old;
        }

        void Label(Rect rect, string value, int size, Color color, bool bold = false)
        {
            GUI.Label(rect, WorkshopText.Simplify(value), new GUIStyle(GUI.skin.label) { font = hudFont, fontSize = size, fontStyle = bold ? FontStyle.Bold : FontStyle.Normal,
                wordWrap = true, normal = { textColor = color } });
        }
    }
}
