using UnityEngine;

namespace UndergroundCatEmpire
{
    /// <summary>
    /// Manages random in-game events (pop-up encounters, bonuses, choices).
    /// Phase 0: Pure stubs.
    /// </summary>
    public class EventManager : MonoBehaviour
    {
        // ── Constants ──────────────────────────────────────────────
        private const float EVENT_INTERVAL = 90f;

        // ── Backing Fields ─────────────────────────────────────────
        [Header("Debug – Event State")]
        [SerializeField] private bool _hasActiveEvent;
        private float _timer;

        [Header("Event Durations")]
        [SerializeField] private float _catStrikeTimer;
        [SerializeField] private float _pipeBurstTimer;

        // ── Unity Lifecycle ────────────────────────────────────────
        private void Awake()
        {
            _catStrikeTimer = 0f;
            _pipeBurstTimer = 0f;
        }

        private void Start()
        {
            StartEventTimer();
        }

        // ── Public API ─────────────────────────────────────────────

        public bool IsCatStrikeActive() => _catStrikeTimer > 0f;
        public bool IsPipeBurstActive() => _pipeBurstTimer > 0f;

        public void StartCatStrike(float duration)
        {
            _catStrikeTimer = duration;
            if (GameManager.Instance != null && GameManager.Instance.ResourceMgr != null)
                GameManager.Instance.ResourceMgr.RecalculateProduction();
        }

        public void StartPipeBurst(float duration)
        {
            _pipeBurstTimer = duration;
            if (GameManager.Instance != null && GameManager.Instance.ResourceMgr != null)
                GameManager.Instance.ResourceMgr.RecalculateProduction();
        }

        public void Tick(float deltaTime)
        {
            // Tick timers
            if (_catStrikeTimer > 0f)
            {
                _catStrikeTimer -= deltaTime;
                if (_catStrikeTimer <= 0f)
                {
                    _catStrikeTimer = 0f;
                    Debug.Log("[EventManager] Cat strike ended.");
                    if (GameManager.Instance != null && GameManager.Instance.ResourceMgr != null)
                        GameManager.Instance.ResourceMgr.RecalculateProduction();
                }
            }

            if (_pipeBurstTimer > 0f)
            {
                _pipeBurstTimer -= deltaTime;
                if (_pipeBurstTimer <= 0f)
                {
                    _pipeBurstTimer = 0f;
                    Debug.Log("[EventManager] Pipe burst resolved.");
                    if (GameManager.Instance != null && GameManager.Instance.ResourceMgr != null)
                        GameManager.Instance.ResourceMgr.RecalculateProduction();
                }
            }

            if (_hasActiveEvent) return;

            // Wait until player has at least 100 cans to start events
            if (GameManager.Instance == null || GameManager.Instance.ResourceMgr.Cans < 100) return;

            _timer -= deltaTime;
            if (_timer <= 0)
            {
                TriggerRandomEvent();
            }
        }

        public void TriggerRandomEvent()
        {
            _hasActiveEvent = true;
            
            if (GameManager.Instance.UIMgr == null || GameManager.Instance.UIMgr.EventPopup == null)
            {
                ResolveEventOption(0); // Auto fallback
                return;
            }

            int eventId = Random.Range(0, 5); // 5 events (0 to 4)
            var popup = GameManager.Instance.UIMgr.EventPopup;
            var resMgr = GameManager.Instance.ResourceMgr;

            switch (eventId)
            {
                case 0: // Dog Patrol
                    popup.ShowEvent(
                        "狗狗巡邏",
                        "地面上的狗狗似乎發現了地下入口，正在入口處探頭探腦！",
                        "用罐罐賄賂 (花費 50 罐罐)",
                        () => {
                            if (resMgr.SpendCans(50))
                            {
                                popup.ShowEvent(
                                    "狗狗巡邏 - 結果",
                                    "你用 50 罐罐賄賂了狗狗，牠搖搖尾巴高興地離開了。",
                                    "平安無事",
                                    () => ResolveEventOption(0),
                                    "",
                                    null
                                );
                            }
                        },
                        "全體裝死 (50% 機率成功)",
                        () => {
                            if (Random.value < 0.5f)
                            {
                                popup.ShowEvent(
                                    "狗狗巡邏 - 結果",
                                    "全體裝死成功！狗狗探頭看了看，以為只是一座廢棄礦坑就離開了。",
                                    "好險...",
                                    () => ResolveEventOption(0),
                                    "",
                                    null
                                );
                            }
                            else
                            {
                                double lost = System.Math.Floor(resMgr.Cans * 0.1);
                                resMgr.Cans -= lost;
                                popup.ShowEvent(
                                    "狗狗巡邏 - 結果",
                                    $"裝死失敗！狗狗闖進來發現了你們，慌亂中你們損失了 {NumberFormatter.FormatNumber(lost)} 罐罐！",
                                    "可惡...",
                                    () => ResolveEventOption(0),
                                    "",
                                    null
                                );
                            }
                        }
                    );
                    popup.SetOption1Interactable(resMgr.CanAfford(50));
                    break;

                case 1: // Mysterious Box
                    popup.ShowEvent(
                        "神秘紙箱",
                        "地下通道出現了一個沒見過的神秘紙箱，發出奇怪的聲音！",
                        "直接打開 (風險自負)",
                        () => {
                            if (Random.value < 0.5f)
                            {
                                resMgr.Cans += 100;
                                popup.ShowEvent(
                                    "神秘紙箱 - 結果",
                                    "你打開了紙箱，裡面居然裝滿了完好無損的罐罐！獲得了 100 罐罐！",
                                    "收下罐罐",
                                    () => ResolveEventOption(0),
                                    "",
                                    null
                                );
                            }
                            else
                            {
                                double lost = System.Math.Min(resMgr.Cans, 50);
                                resMgr.Cans -= lost;
                                popup.ShowEvent(
                                    "神秘紙箱 - 結果",
                                    $"你打開了紙箱，沒想到裡面藏著一隻彈簧小丑！驚嚇中貓咪們打翻了 {NumberFormatter.FormatNumber(lost)} 罐罐。",
                                    "倒楣...",
                                    () => ResolveEventOption(0),
                                    "",
                                    null
                                );
                            }
                        },
                        "送到研究室",
                        () => {
                            if (GameManager.Instance.RoomMgr != null && GameManager.Instance.RoomMgr.GetTotalRoomLevel(RoomType.ResearchLab) > 0)
                            {
                                resMgr.Cans += 150;
                                popup.ShowEvent(
                                    "神秘紙箱 - 結果",
                                    "紙箱被送到研究室，研究員貓貓們從中解析出了珍貴的技術與物資！獲得了 150 罐罐！",
                                    "研究成功",
                                    () => ResolveEventOption(0),
                                    "",
                                    null
                                );
                            }
                            else
                            {
                                resMgr.Cans += 30;
                                popup.ShowEvent(
                                    "神秘紙箱 - 結果",
                                    "因為你還沒有建造紙箱研究室，貓貓們只能粗暴拆解紙箱，只撿到了 30 罐罐。",
                                    "聊勝於無",
                                    () => ResolveEventOption(0),
                                    "",
                                    null
                                );
                            }
                        }
                    );
                    popup.SetOption1Interactable(true);
                    break;

                case 2: // Cat Strike
                    popup.ShowEvent(
                        "貓咪罷工",
                        "貓咪們表示罐罐口味太單調，抗議並發起罷工！",
                        "發放高級罐罐 (花費 100 罐罐)",
                        () => {
                            if (resMgr.SpendCans(100))
                            {
                                popup.ShowEvent(
                                    "貓咪罷工 - 結果",
                                    "你給貓咪們發放了高級罐罐，大家非常滿意，幹勁十足地回去工作了！",
                                    "大家開心",
                                    () => ResolveEventOption(0),
                                    "",
                                    null
                                );
                            }
                        },
                        "開會溝通 (生產效率降低)",
                        () => {
                            StartCatStrike(60f);
                            popup.ShowEvent(
                                "貓咪罷工 - 結果",
                                "你召開了冗長的會議進行溝通。雖然貓咪勉强回去工作，但士氣大減！接下來 60 秒全局產量減少 30%！",
                                "勉强接受",
                                () => ResolveEventOption(0),
                                "",
                                null
                            );
                        }
                    );
                    popup.SetOption1Interactable(resMgr.CanAfford(100));
                    break;

                case 3: // Stray Cat
                    popup.ShowEvent(
                        "流浪貓加入",
                        "一隻流浪貓聽說這裡有穩定的罐罐供應，想加入你的帝國。",
                        "歡迎加入 (獲得 1 貓工)",
                        () => {
                            var catMgr = GameManager.Instance.CatMgr;
                            if (catMgr.MinerCatCount < catMgr.CatCapacity)
                            {
                                catMgr.AddMinerCat(1);
                                popup.ShowEvent(
                                    "流浪貓加入 - 結果",
                                    "流浪貓高興地拿起了鏟子，成為了你的新礦工！",
                                    "歡迎！",
                                    () => ResolveEventOption(0),
                                    "",
                                    null
                                );
                            }
                            else
                            {
                                resMgr.Cans += 30;
                                popup.ShowEvent(
                                    "流浪貓加入 - 結果",
                                    "由於宿舍容量已滿，流浪貓無法加入。但牠留下了 30 罐罐作為借宿謝禮後離去了。",
                                    "祝你好運",
                                    () => ResolveEventOption(0),
                                    "",
                                    null
                                );
                            }
                        },
                        "拒絕並給予路費 (+50 罐罐)",
                        () => {
                            resMgr.Cans += 50;
                            popup.ShowEvent(
                                "流浪貓加入 - 結果",
                                "你拒絕了牠的加入，但給了牠一些路費。作為回禮，牠告訴了你一個藏有罐罐的秘密地點！獲得 50 罐罐！",
                                "再見",
                                () => ResolveEventOption(0),
                                "",
                                null
                            );
                        }
                    );
                    popup.SetOption1Interactable(true);
                    break;

                case 4: // Pipe Burst
                    popup.ShowEvent(
                        "地下水管破裂",
                        "基地地下水管破裂，水流淹沒了礦坑，暫時無法正常運作！",
                        "立刻修理 (花費 150 罐罐)",
                        () => {
                            if (resMgr.SpendCans(150))
                            {
                                popup.ShowEvent(
                                    "地下水管破裂 - 結果",
                                    "你立刻請水電貓修好了水管，礦坑毫無損失！",
                                    "效率一流",
                                    () => ResolveEventOption(0),
                                    "",
                                    null
                                );
                            }
                        },
                        "暫時不管 (生產效率減半)",
                        () => {
                            StartPipeBurst(60f);
                            popup.ShowEvent(
                                "地下水管破裂 - 結果",
                                "你決定暫時不管。礦坑被水淹沒了一半，接下來 60 秒礦坑產量減半！",
                                "唉...",
                                () => ResolveEventOption(0),
                                "",
                                null
                            );
                        }
                    );
                    popup.SetOption1Interactable(resMgr.CanAfford(150));
                    break;
            }
        }

        public void ResolveEventOption(int optionIndex)
        {
            _hasActiveEvent = false;
            StartEventTimer();
            if (GameManager.Instance != null)
            {
                if (GameManager.Instance.UIMgr != null)
                    GameManager.Instance.UIMgr.RefreshRuntimeTexts();
                if (GameManager.Instance.SaveMgr != null)
                    GameManager.Instance.SaveMgr.Save();
            }
        }

        public bool HasActiveEvent()
        {
            return _hasActiveEvent;
        }

        public void StartEventTimer()
        {
            _timer = EVENT_INTERVAL;
            Debug.Log($"[EventManager] StartEventTimer() – timer started ({EVENT_INTERVAL}s).");
        }
    }
}
