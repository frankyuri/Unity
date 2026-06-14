using UnityEngine;
using UnityEngine.UI;
using TMPro;

namespace UndergroundCatEmpire
{
    /// <summary>
    /// Central UI controller – updates HUD texts, manages panels and popups.
    /// Phase 0: Skeleton with null-safe text updates.
    /// </summary>
    public class UIManager : MonoBehaviour
    {
        // ── TopBar Text References ─────────────────────────────────
        [Header("TopBar")]
        [SerializeField] private TMP_Text cansText;
        [SerializeField] private TMP_Text cansPerSecondText;
        [SerializeField] private TMP_Text catCountText;

        // ── Panel References ───────────────────────────────────────
        [Header("Panels")]
        [SerializeField] private Transform baseGridPanel;
        [SerializeField] private Transform actionPanel;
        [SerializeField] private GameObject popupPanel;
        [SerializeField] private GameObject detailPanelRoot;

        // ── Button References ──────────────────────────────────────
        [Header("Buttons")]
        [SerializeField] private Button clickButton;
        [SerializeField] private Button recruitButton;
        [SerializeField] private Button upgradeButton;

        private RoomDetailPanel _detailPanel;
        public EventPopupUI EventPopup { get; private set; }

        // Room type cycling for empty cell building
        private static readonly RoomType[] BuildableRooms = {
            RoomType.Mine, RoomType.Dormitory, RoomType.CommandCenter,
            RoomType.Warehouse, RoomType.ResearchLab
        };
        private int _buildRoomTypeIndex = 0;
        private int _lastEmptyCellIndex = -1;

        private void Start()
        {
            if (clickButton != null)
            {
                var trigger = clickButton.gameObject.AddComponent<PointerDownTrigger>();
                trigger.onPointerDown.AddListener(() => 
                {
                    if (GameManager.Instance != null && GameManager.Instance.ResourceMgr != null)
                    {
                        double clickPower = GameManager.Instance.ResourceMgr.ClickPower;
                        GameManager.Instance.ResourceMgr.OnClickGainCans();
                        CreateFloatingText($"+{clickPower}", GetClickPosition());
                    }
                });
            }

            if (recruitButton != null)
            {
                recruitButton.onClick.AddListener(() =>
                {
                    if (GameManager.Instance != null && GameManager.Instance.CatMgr != null)
                    {
                        GameManager.Instance.CatMgr.RecruitMinerCat();
                    }
                });
            }

            if (upgradeButton != null)
            {
                upgradeButton.onClick.AddListener(() =>
                {
                    if (EventPopup != null)
                    {
                        EventPopup.ShowEvent(
                            "提示",
                            "要建設或升級房間，請直接點選上方的 3x3 九宮格格子。\n\n<align=left>• <b>【建造】</b>：將空地轉為各類功能房間\n• <b>【升級】</b>：提升等級以獲得更多生產力\n• <b>【解鎖】</b>：花費罐罐擴展你的地下領地！</align>",
                            "我知道了",
                            () => {},
                            "",
                            null
                        );
                    }
                });
            }

            // Setup grid cells
            if (baseGridPanel != null)
            {
                var cells = baseGridPanel.GetComponentsInChildren<RoomCellUI>();
                for (int i = 0; i < cells.Length; i++)
                {
                    cells[i].Setup(i);
                }
            }

            if (popupPanel != null)
            {
                EventPopup = popupPanel.GetComponentInChildren<EventPopupUI>(true);
            }

            if (detailPanelRoot != null)
            {
                _detailPanel = detailPanelRoot.GetComponentInChildren<RoomDetailPanel>(true);
            }
        }

        public void OnCellClicked(int index)
        {
            if (_detailPanel == null || GameManager.Instance.GridMgr == null) return;

            var cell = GameManager.Instance.GridMgr.GetCell(index);
            if (cell == null) return;

            if (cell.Status == GridCellStatus.Locked)
            {
                int cost = GameManager.Instance.GridMgr.GetNextUnlockCost();
                _detailPanel.ShowLockedDetail(cost);
                _detailPanel.SetupActionButton(() => {
                    GameManager.Instance.GridMgr.UnlockCell(index);
                    _detailPanel.Hide();
                });
            }
            else if (cell.Status == GridCellStatus.Empty)
            {
                // Cycle room type if clicking the same empty cell again
                if (_lastEmptyCellIndex == index)
                {
                    _buildRoomTypeIndex = (_buildRoomTypeIndex + 1) % BuildableRooms.Length;
                }
                else
                {
                    _buildRoomTypeIndex = 0;
                    _lastEmptyCellIndex = index;
                }

                RoomType toBuild = BuildableRooms[_buildRoomTypeIndex];
                var buildData = GameManager.Instance.RoomMgr.GetRoomData(toBuild);
                string roomName = buildData != null ? buildData.DisplayName : toBuild.ToString();
                string roomDesc = buildData != null ? buildData.Description : "";
                double cost = GameManager.Instance.RoomMgr.GetBuildCost(toBuild);

                _detailPanel.ShowEmptyDetail(roomName, roomDesc, cost);
                _detailPanel.SetupActionButton(() => {
                    GameManager.Instance.GridMgr.BuildRoom(index, toBuild);
                    _lastEmptyCellIndex = -1;
                    _buildRoomTypeIndex = 0;
                    _detailPanel.Hide();
                });
            }
            else if (cell.Status == GridCellStatus.Built)
            {
                var roomData = GameManager.Instance.RoomMgr.GetRoomData(cell.RoomType);
                string rName = roomData != null ? roomData.DisplayName : cell.RoomType.ToString();
                string effectStr = roomData != null ? $"\u6548\u679C: +{roomData.GetValueAtLevel(cell.RoomLevel)}" : "";
                int maxLvl = roomData != null ? roomData.MaxLevel : 99;
                string levelStr = $"Lv.{cell.RoomLevel} / Lv.{maxLvl}";
                
                if (cell.RoomLevel >= maxLvl)
                {
                    // Max level reached
                    _detailPanel.ShowRoomDetail(rName, levelStr, effectStr, "\u5DF2\u9054\u6700\u9AD8\u7B49\u7D1A\uFF01", -1);
                }
                else
                {
                    double cost = GameManager.Instance.RoomMgr.GetUpgradeCost(cell.RoomType, cell.RoomLevel);
                    _detailPanel.ShowRoomDetail(rName, levelStr, effectStr, $"\u5347\u7D1A\u8CBB\u7528\uFF1A{cost} \u7F50\u7F50", cost);
                    _detailPanel.SetupActionButton(() => {
                        GameManager.Instance.RoomMgr.UpgradeRoom(index);
                        OnCellClicked(index); // Refresh panel with new data
                    });
                }
            }
        }

        // ── Public API ─────────────────────────────────────────────

        /// <summary>Full UI refresh – called once at start and after major changes.</summary>
        public void RefreshAll()
        {
            Debug.Log("[UIManager] RefreshAll() – full UI refresh (stub).");
            RefreshRuntimeTexts();
            RefreshGridUI();
            UpdateButtonStates();
        }

        public void RefreshGridUI()
        {
            if (baseGridPanel == null || GameManager.Instance.GridMgr == null || GameManager.Instance.RoomMgr == null) return;

            var cells = baseGridPanel.GetComponentsInChildren<RoomCellUI>();
            for (int i = 0; i < cells.Length; i++)
            {
                var data = GameManager.Instance.GridMgr.GetCell(i);
                if (data == null) continue;

                if (data.Status == GridCellStatus.Locked)
                {
                    cells[i].SetLocked(GameManager.Instance.GridMgr.GetNextUnlockCost());
                }
                else if (data.Status == GridCellStatus.Empty)
                {
                    cells[i].SetEmpty();
                }
                else if (data.Status == GridCellStatus.Built)
                {
                    var roomData = GameManager.Instance.RoomMgr.GetRoomData(data.RoomType);
                    string rName = roomData != null ? roomData.DisplayName : data.RoomType.ToString();
                    string effStr = roomData != null ? $"+{roomData.GetValueAtLevel(data.RoomLevel)}" : "";
                    cells[i].UpdateDisplay(rName, $"Lv.{data.RoomLevel}", effStr);
                }
            }
        }

        /// <summary>Update TopBar texts every frame with current values.</summary>
        public void RefreshRuntimeTexts()
        {
            if (GameManager.Instance == null || GameManager.Instance.ResourceMgr == null)
                return;

            var res = GameManager.Instance.ResourceMgr;

            if (cansText != null)
            {
                cansText.text = $"\u7F50\u7F50\uFF1A{NumberFormatter.FormatNumber(res.Cans)}";
            }

            if (cansPerSecondText != null)
            {
                string debuffText = "";
                if (GameManager.Instance.EventMgr != null)
                {
                    if (GameManager.Instance.EventMgr.IsCatStrikeActive())
                        debuffText = " (貓咪罷工中!)";
                    else if (GameManager.Instance.EventMgr.IsPipeBurstActive())
                        debuffText = " (水管破裂!)";
                }
                cansPerSecondText.text = $"\u7522\u91CF\uFF1A{NumberFormatter.FormatNumber(res.CansPerSecond)}/\u79D2{debuffText}";
            }

            if (catCountText != null)
            {
                var catMgr = GameManager.Instance.CatMgr;
                if (catMgr != null)
                {
                    catCountText.text = $"\u8C93\u54AA\uFF1A{catMgr.MinerCatCount}/{catMgr.CatCapacity}";
                }
            }

            UpdateButtonStates();
        }

        /// <summary>Show a popup with a message.</summary>
        public void ShowPopup(string message)
        {
            // TODO: Set popup text, activate popupPanel
            Debug.Log($"[UIManager] ShowPopup(\"{message}\") – stub.");

            if (popupPanel != null)
            {
                popupPanel.SetActive(true);
            }
        }

        /// <summary>Hide the popup panel.</summary>
        public void HidePopup()
        {
            // TODO: Deactivate popupPanel
            Debug.Log("[UIManager] HidePopup() – stub.");

            if (popupPanel != null)
            {
                popupPanel.SetActive(false);
            }
        }

        public void UpdateButtonStates()
        {
            if (GameManager.Instance == null || GameManager.Instance.CatMgr == null) return;

            if (recruitButton != null)
            {
                bool canRecruit = GameManager.Instance.CatMgr.CanRecruitMinerCat();
                recruitButton.interactable = canRecruit;
                
                var txt = recruitButton.GetComponentInChildren<TMP_Text>();
                if (txt != null)
                {
                    double cost = GameManager.Instance.CatMgr.GetNextRecruitCost();
                    int count = GameManager.Instance.CatMgr.MinerCatCount;
                    int cap = GameManager.Instance.CatMgr.CatCapacity;
                    
                    if (count >= cap)
                        txt.text = "\u8C93\u54AA\u5DF2\u6EFF\uFF0C\u8ACB\u5347\u7D1A\u5BBF\u820D";
                    else
                        txt.text = $"\u62DB\u52DF\u7926\u5DE5\u8C93 ({cost} \u7F50\u7F50)";
                }
            }
        }

        private void CreateFloatingText(string text, Vector2 screenPos)
        {
            var go = new GameObject("FloatingText");
            go.transform.SetParent(baseGridPanel != null ? baseGridPanel.parent : transform, false);
            
            var rect = go.AddComponent<RectTransform>();
            rect.sizeDelta = new Vector2(200, 50);
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.zero;
            rect.pivot = new Vector2(0.5f, 0.5f);
            
            var txt = go.AddComponent<TextMeshProUGUI>();
            txt.fontSize = 36;
            txt.alignment = TextAlignmentOptions.Center;
            txt.fontStyle = FontStyles.Bold;
            txt.textWrappingMode = TextWrappingModes.NoWrap;
            
            var ft = go.AddComponent<FloatingTextUI>();
            ft.Setup(text, screenPos, new Color(1f, 0.8f, 0.2f, 1f));
        }

        private Vector2 GetClickPosition()
        {
            try
            {
                return Input.mousePosition;
            }
            catch (System.InvalidOperationException)
            {
                return new Vector2(Screen.width / 2f, Screen.height / 2f);
            }
        }
    }
}
