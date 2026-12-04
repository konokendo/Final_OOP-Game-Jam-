using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

namespace CardDuel
{
    /// <summary>
    /// ชั้น View: สร้างหน้าจอ uGUI ด้วยโค้ด แล้วฟัง event จากตรรกะเกมเพื่ออัปเดตหน้าจอ
    /// ส่งคำสั่งกลับไปผ่าน HumanPlayer.SubmitAction / SubmitDefense เท่านั้น ไม่แตะกติกาเอง
    /// ข้อความเป็นภาษาอังกฤษ เพราะฟอนต์ในตัว Unity ไม่มีอักษรไทย
    /// อยากใช้ภาษาไทย: ลากฟอนต์ไทยใส่ช่อง UiFont (ต้องเป็น Font ธรรมดา ไม่ใช่ TMP) ก่อน Init
    /// </summary>
    public class GameUI : MonoBehaviour
    {
        private const int MaxLogLines = 14;

        public Font UiFont;

        private GameManager _game;
        private HumanPlayer _human;
        private BotPlayer _bot;
        private Font _font;

        private StatBar _botHp, _botSp, _humanHp, _humanSp;
        private UnityEngine.UI.Text _botHandText, _statusText, _logText, _defenseText, _gameOverText;
        private RectTransform _handRoot;
        private UnityEngine.UI.Button _drawButton, _endButton, _dodgeButton;
        private GameObject _defensePanel, _gameOverPanel;
        private Card _incoming;
        private readonly Queue<string> _logLines = new Queue<string>();

        public void Init(GameManager game)
        {
            _game = game;
            _human = game.Human;
            _bot = game.Bot;

            ResolveFont();
            EnsureEventSystem();
            BuildLayout();

            _human.Changed += OnCombatantChanged;
            _bot.Changed += OnCombatantChanged;
            _human.ActionRequested += OnActionRequested;
            _human.DefenseRequested += OnDefenseRequested;
            _human.InputClosed += OnInputClosed;
            _game.GameStarted += OnGameStarted;
            _game.TurnStarted += OnTurnStarted;
            _game.GameOver += OnGameOver;
            _game.Log += AddLog;

            Refresh();
        }

        private void OnDestroy()
        {
            if (_game == null) return;
            _human.Changed -= OnCombatantChanged;
            _bot.Changed -= OnCombatantChanged;
            _human.ActionRequested -= OnActionRequested;
            _human.DefenseRequested -= OnDefenseRequested;
            _human.InputClosed -= OnInputClosed;
            _game.GameStarted -= OnGameStarted;
            _game.TurnStarted -= OnTurnStarted;
            _game.GameOver -= OnGameOver;
            _game.Log -= AddLog;
        }

        // ---------- event จากตรรกะเกม ----------

        private void OnCombatantChanged(Combatant _) { Refresh(); }

        private void OnGameStarted()
        {
            _gameOverPanel.SetActive(false);
            _defensePanel.SetActive(false);
            _incoming = null;
            _logLines.Clear();
            _logText.text = string.Empty;
            _statusText.text = string.Empty;
            Refresh();
        }

        private void OnTurnStarted(Combatant actor)
        {
            _statusText.text = actor == _human ? "Your turn" : "Bot's turn...";
            Refresh();
        }

        private void OnActionRequested()
        {
            _statusText.text = "Your turn: play a card, draw, or end turn";
            Refresh();
        }

        private void OnDefenseRequested(Card card)
        {
            _incoming = card;
            int cost = GameRules.DodgeCost(card.Damage);
            _defenseText.text = "Incoming attack!\n" + card.Damage + " DMG";
            _dodgeButton.GetComponentInChildren<UnityEngine.UI.Text>().text = "Dodge\n(-" + cost + " SP)";
            _dodgeButton.interactable = _human.CanAfford(cost);
            _defensePanel.SetActive(true);
            _statusText.text = "Dodge or take the hit?";
            Refresh();
        }

        private void OnInputClosed()
        {
            if (_defensePanel != null) _defensePanel.SetActive(false);
            _incoming = null;
            Refresh();
        }

        private void OnGameOver(Combatant winner)
        {
            _gameOverText.text = winner == _human ? "YOU WIN!" : "YOU LOSE";
            _gameOverPanel.SetActive(true);
            Refresh();
        }

        private void AddLog(string line)
        {
            _logLines.Enqueue(line);
            while (_logLines.Count > MaxLogLines) _logLines.Dequeue();
            _logText.text = string.Join("\n", _logLines);
        }

        // ---------- คำสั่งจากปุ่ม ----------

        private void OnCardClicked(Card card) { _human.SubmitAction(TurnAction.Play(card)); }
        private void OnDrawClicked() { _human.SubmitAction(TurnAction.Draw()); }
        private void OnEndTurnClicked() { _human.SubmitAction(TurnAction.End()); }
        private void OnDodgeClicked() { _human.SubmitDefense(DefenseChoice.Dodge); }
        private void OnTakeClicked() { _human.SubmitDefense(DefenseChoice.TakeDamage); }
        private void OnRestartClicked() { _game.StartGame(); }

        // ---------- อัปเดตหน้าจอ ----------

        private void Refresh()
        {
            if (_humanHp == null) return;   // ยังสร้าง UI ไม่เสร็จ

            _humanHp.Set(_human.Hp, GameRules.MaxHp);
            _humanSp.Set(_human.Sp, GameRules.MaxSp);
            _botHp.Set(_bot.Hp, GameRules.MaxHp);
            _botSp.Set(_bot.Sp, GameRules.MaxSp);
            _botHandText.text = "Bot hand: " + _bot.Hand.Count + " cards";

            bool canAct = _human.IsWaitingForAction;
            _drawButton.interactable = canAct && _human.CanAfford(GameRules.DrawCost);
            _endButton.interactable = canAct;

            RebuildHand(canAct);
        }

        private void RebuildHand(bool canAct)
        {
            for (int i = _handRoot.childCount - 1; i >= 0; i--)
            {
                Transform child = _handRoot.GetChild(i);
                child.gameObject.SetActive(false);   // ออกจาก layout ทันที
                Destroy(child.gameObject);
            }

            foreach (Card card in _human.Hand.Cards)
            {
                Card captured = card;
                bool playable = canAct && _human.CanAfford(card.SpCost);

                RectTransform rt = NewRect("Card", _handRoot);
                UnityEngine.UI.Image bg = rt.gameObject.AddComponent<UnityEngine.UI.Image>();
                bg.color = CardColor(card.Damage);

                UnityEngine.UI.LayoutElement size = rt.gameObject.AddComponent<UnityEngine.UI.LayoutElement>();
                size.preferredWidth = 160;
                size.preferredHeight = 220;

                UnityEngine.UI.Button button = rt.gameObject.AddComponent<UnityEngine.UI.Button>();
                button.targetGraphic = bg;
                button.interactable = playable;
                button.onClick.AddListener(() => OnCardClicked(captured));

                NewText("Label", rt,
                    "<size=72><b>" + card.Damage + "</b></size>\nDMG\n" + card.SpCost + " SP",
                    30, TextAnchor.MiddleCenter, Vector2.zero, Vector2.one);
            }
        }

        private static Color CardColor(int damage)
        {
            if (damage <= 3) return new Color(0.25f, 0.55f, 0.35f);
            if (damage <= 6) return new Color(0.25f, 0.45f, 0.75f);
            if (damage <= 9) return new Color(0.80f, 0.45f, 0.15f);
            return new Color(0.80f, 0.20f, 0.20f);
        }

        // ---------- สร้างหน้าจอ ----------

        private void BuildLayout()
        {
            var canvasGo = new GameObject("CardDuelCanvas", typeof(RectTransform));
            canvasGo.transform.SetParent(transform, false);

            Canvas canvas = canvasGo.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;

            UnityEngine.UI.CanvasScaler scaler = canvasGo.AddComponent<UnityEngine.UI.CanvasScaler>();
            scaler.uiScaleMode = UnityEngine.UI.CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920, 1080);
            scaler.matchWidthOrHeight = 0.5f;
            canvasGo.AddComponent<UnityEngine.UI.GraphicRaycaster>();

            Transform root = canvasGo.transform;

            NewPanel("Background", root, new Color(0.08f, 0.09f, 0.13f), Vector2.zero, Vector2.one);

            // ฝั่งบอท (บน)
            _botHp = NewBar(root, "BotHp", "BOT HP", new Color(0.80f, 0.22f, 0.22f), new Vector2(0.30f, 0.91f), new Vector2(0.70f, 0.96f));
            _botSp = NewBar(root, "BotSp", "BOT SP", new Color(0.25f, 0.55f, 0.95f), new Vector2(0.30f, 0.85f), new Vector2(0.70f, 0.90f));
            _botHandText = NewText("BotHand", root, string.Empty, 28, TextAnchor.MiddleCenter, new Vector2(0.30f, 0.79f), new Vector2(0.70f, 0.84f));

            // สถานะกลางจอ
            _statusText = NewText("Status", root, string.Empty, 44, TextAnchor.MiddleCenter, new Vector2(0.28f, 0.54f), new Vector2(0.78f, 0.72f));

            // บันทึกเหตุการณ์ (ซ้าย)
            UnityEngine.UI.Image logPanel = NewPanel("LogPanel", root, new Color(0f, 0f, 0f, 0.35f), new Vector2(0.02f, 0.30f), new Vector2(0.26f, 0.80f));
            _logText = NewText("LogText", logPanel.transform, string.Empty, 20, TextAnchor.UpperLeft, Vector2.zero, Vector2.one);
            _logText.rectTransform.offsetMin = new Vector2(12f, 12f);
            _logText.rectTransform.offsetMax = new Vector2(-12f, -12f);

            // ฝั่งผู้เล่น (ล่าง)
            _humanHp = NewBar(root, "HumanHp", "YOU HP", new Color(0.80f, 0.22f, 0.22f), new Vector2(0.30f, 0.36f), new Vector2(0.70f, 0.41f));
            _humanSp = NewBar(root, "HumanSp", "YOU SP", new Color(0.25f, 0.55f, 0.95f), new Vector2(0.30f, 0.30f), new Vector2(0.70f, 0.35f));

            // มือ
            RectTransform hand = NewRect("Hand", root);
            Stretch(hand, new Vector2(0.12f, 0.02f), new Vector2(0.76f, 0.29f));
            UnityEngine.UI.HorizontalLayoutGroup layout = hand.gameObject.AddComponent<UnityEngine.UI.HorizontalLayoutGroup>();
            layout.spacing = 20f;
            layout.childAlignment = TextAnchor.MiddleCenter;
            layout.childControlWidth = true;
            layout.childControlHeight = true;
            layout.childForceExpandWidth = false;
            layout.childForceExpandHeight = false;
            _handRoot = hand;

            // ปุ่มจั่วและจบเทิร์น (ขวา)
            _drawButton = NewButton("DrawButton", root, "Draw card\n(-" + GameRules.DrawCost + " SP)", new Color(0.35f, 0.35f, 0.55f),
                new Vector2(0.80f, 0.17f), new Vector2(0.97f, 0.27f), OnDrawClicked);
            _endButton = NewButton("EndTurnButton", root, "End turn", new Color(0.55f, 0.35f, 0.35f),
                new Vector2(0.80f, 0.04f), new Vector2(0.97f, 0.14f), OnEndTurnClicked);

            // หน้าต่างเลือกหลบ/รับ
            UnityEngine.UI.Image defense = NewPanel("DefensePanel", root, new Color(0.05f, 0.05f, 0.08f, 0.96f), new Vector2(0.30f, 0.42f), new Vector2(0.70f, 0.74f));
            _defensePanel = defense.gameObject;
            _defenseText = NewText("DefenseText", defense.transform, string.Empty, 40, TextAnchor.MiddleCenter, new Vector2(0.05f, 0.52f), new Vector2(0.95f, 0.95f));
            _dodgeButton = NewButton("DodgeButton", defense.transform, "Dodge", new Color(0.25f, 0.55f, 0.35f),
                new Vector2(0.08f, 0.08f), new Vector2(0.48f, 0.46f), OnDodgeClicked);
            NewButton("TakeButton", defense.transform, "Take hit", new Color(0.65f, 0.25f, 0.25f),
                new Vector2(0.52f, 0.08f), new Vector2(0.92f, 0.46f), OnTakeClicked);
            _defensePanel.SetActive(false);

            // หน้าจบเกม
            UnityEngine.UI.Image over = NewPanel("GameOverPanel", root, new Color(0f, 0f, 0f, 0.80f), Vector2.zero, Vector2.one);
            _gameOverPanel = over.gameObject;
            _gameOverText = NewText("GameOverText", over.transform, string.Empty, 96, TextAnchor.MiddleCenter, new Vector2(0.2f, 0.5f), new Vector2(0.8f, 0.72f));
            NewButton("RestartButton", over.transform, "Play again", new Color(0.25f, 0.55f, 0.35f),
                new Vector2(0.40f, 0.30f), new Vector2(0.60f, 0.40f), OnRestartClicked);
            _gameOverPanel.SetActive(false);
        }

        private void ResolveFont()
        {
            if (UiFont != null) _font = UiFont;
            else _font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            if (_font == null) _font = Font.CreateDynamicFontFromOSFont("Arial", 16);
        }

        /// <summary>ถ้าในซีนไม่มี EventSystem ให้สร้าง โดยเลือกโมดูล input ให้ตรงกับโปรเจกต์ (Input System ใหม่ หรือแบบเดิม)</summary>
        private static void EnsureEventSystem()
        {
            if (UnityEngine.Object.FindFirstObjectByType<UnityEngine.EventSystems.EventSystem>() != null) return;

            var go = new GameObject("EventSystem", typeof(UnityEngine.EventSystems.EventSystem));
            Type inputSystemModule = Type.GetType("UnityEngine.InputSystem.UI.InputSystemUIInputModule, Unity.InputSystem");
            if (inputSystemModule != null)
            {
                Component module = go.AddComponent(inputSystemModule);
                var assign = inputSystemModule.GetMethod("AssignDefaultActions");
                if (assign != null) assign.Invoke(module, null);
            }
            else
            {
                go.AddComponent<UnityEngine.EventSystems.StandaloneInputModule>();
            }
        }

        // ---------- ตัวช่วยสร้าง UI ----------

        private static RectTransform NewRect(string name, Transform parent)
        {
            var go = new GameObject(name, typeof(RectTransform));
            go.transform.SetParent(parent, false);
            return (RectTransform)go.transform;
        }

        private static void Stretch(RectTransform rt, Vector2 min, Vector2 max)
        {
            rt.anchorMin = min;
            rt.anchorMax = max;
            rt.offsetMin = Vector2.zero;
            rt.offsetMax = Vector2.zero;
        }

        private static UnityEngine.UI.Image NewPanel(string name, Transform parent, Color color, Vector2 min, Vector2 max)
        {
            RectTransform rt = NewRect(name, parent);
            Stretch(rt, min, max);
            UnityEngine.UI.Image image = rt.gameObject.AddComponent<UnityEngine.UI.Image>();
            image.color = color;
            return image;
        }

        private UnityEngine.UI.Text NewText(string name, Transform parent, string text, int size, TextAnchor align, Vector2 min, Vector2 max)
        {
            RectTransform rt = NewRect(name, parent);
            Stretch(rt, min, max);
            UnityEngine.UI.Text label = rt.gameObject.AddComponent<UnityEngine.UI.Text>();
            label.font = _font;
            label.text = text;
            label.fontSize = size;
            label.alignment = align;
            label.color = Color.white;
            label.horizontalOverflow = HorizontalWrapMode.Wrap;
            label.verticalOverflow = VerticalWrapMode.Overflow;
            label.raycastTarget = false;
            return label;
        }

        private UnityEngine.UI.Button NewButton(string name, Transform parent, string label, Color color, Vector2 min, Vector2 max, UnityAction onClick)
        {
            UnityEngine.UI.Image image = NewPanel(name, parent, color, min, max);
            UnityEngine.UI.Button button = image.gameObject.AddComponent<UnityEngine.UI.Button>();
            button.targetGraphic = image;
            button.onClick.AddListener(onClick);
            NewText("Label", image.transform, label, 32, TextAnchor.MiddleCenter, Vector2.zero, Vector2.one);
            return button;
        }

        private StatBar NewBar(Transform parent, string name, string label, Color fillColor, Vector2 min, Vector2 max)
        {
            UnityEngine.UI.Image back = NewPanel(name, parent, new Color(0.18f, 0.19f, 0.25f), min, max);

            RectTransform fillRt = NewRect("Fill", back.transform);
            Stretch(fillRt, Vector2.zero, Vector2.one);
            UnityEngine.UI.Image fill = fillRt.gameObject.AddComponent<UnityEngine.UI.Image>();
            fill.color = fillColor;
            fill.raycastTarget = false;

            UnityEngine.UI.Text text = NewText("Label", back.transform, label, 30, TextAnchor.MiddleCenter, Vector2.zero, Vector2.one);
            return new StatBar(label, fill, text);
        }

        /// <summary>แถบ HP/SP: ขยับความกว้างแถบสีตามสัดส่วน และเขียนตัวเลขทับ</summary>
        private sealed class StatBar
        {
            private readonly string _title;
            private readonly UnityEngine.UI.Image _fill;
            private readonly UnityEngine.UI.Text _label;

            public StatBar(string title, UnityEngine.UI.Image fill, UnityEngine.UI.Text label)
            {
                _title = title;
                _fill = fill;
                _label = label;
            }

            public void Set(int value, int max)
            {
                float ratio = max > 0 ? Mathf.Clamp01((float)value / max) : 0f;
                _fill.rectTransform.anchorMax = new Vector2(ratio, 1f);
                _label.text = _title + "  " + value + "/" + max;
            }
        }
    }
}
