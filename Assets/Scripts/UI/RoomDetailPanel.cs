using UnityEngine;
using UnityEngine.UI;
using TMPro;

namespace UndergroundCatEmpire
{
    public class RoomDetailPanel : MonoBehaviour
    {
        [SerializeField] private TMP_Text titleText;
        [SerializeField] private TMP_Text levelText;
        [SerializeField] private TMP_Text effectText;
        [SerializeField] private TMP_Text costText;
        [SerializeField] private Button actionButton;
        [SerializeField] private TMP_Text actionButtonText;
        [SerializeField] private Button closeButton;
        [SerializeField] private GameObject panelRoot;

        private double _currentActionCost = -1;

        private void Awake()
        {
            if (closeButton != null)
            {
                closeButton.onClick.AddListener(Hide);
            }
        }

        private void Update()
        {
            if (panelRoot != null && panelRoot.activeSelf && _currentActionCost >= 0)
            {
                if (actionButton != null && GameManager.Instance != null && GameManager.Instance.ResourceMgr != null)
                {
                    actionButton.interactable = GameManager.Instance.ResourceMgr.CanAfford(_currentActionCost);
                }
            }
        }

        public void ShowRoomDetail(string title, string level, string effect, string cost, double numericCost)
        {
            if (titleText != null) titleText.text = title;
            if (levelText != null) levelText.text = level;
            if (effectText != null) effectText.text = effect;
            if (costText != null) costText.text = cost;

            _currentActionCost = numericCost;

            if (actionButton != null)
            {
                if (numericCost < 0)
                {
                    // Max level - hide upgrade button
                    actionButton.gameObject.SetActive(false);
                }
                else
                {
                    actionButton.gameObject.SetActive(true);
                    if (actionButtonText != null) actionButtonText.text = "\u5347\u7D1A";
                }
            }

            if (panelRoot != null) panelRoot.SetActive(true);
        }

        public void ShowLockedDetail(int cost)
        {
            if (titleText != null) titleText.text = "\u9396\u5B9A\u5340\u57DF";
            if (levelText != null) levelText.text = "";
            if (effectText != null) effectText.text = "\u6B64\u5340\u57DF\u5C1A\u672A\u89E3\u9396";
            if (costText != null) costText.text = $"\u89E3\u9396\u8CBB\u7528\uFF1A{cost} \u7F50\u7F50";
            if (actionButton != null) actionButton.gameObject.SetActive(true);
            if (actionButtonText != null) actionButtonText.text = "\u89E3\u9396";

            _currentActionCost = cost;

            if (panelRoot != null) panelRoot.SetActive(true);
        }

        public void ShowEmptyDetail(string roomName, string roomDesc, double numericCost)
        {
            if (titleText != null) titleText.text = $"\u7A7A\u5730 \u2192 \u5EFA\u9020{roomName}";
            if (levelText != null) levelText.text = roomDesc;
            if (effectText != null) effectText.text = "\uD83D\uDCA1 \u518D\u6B21\u9EDE\u64CA\u540C\u4E00\u683C\u5B50\u53EF\u5207\u63DB\u623F\u9593\u985E\u578B";
            if (costText != null) costText.text = $"\u5EFA\u9020\u8CBB\u7528\uFF1A{numericCost} \u7F50\u7F50";
            if (actionButton != null) actionButton.gameObject.SetActive(true);
            if (actionButtonText != null) actionButtonText.text = "\u5EFA\u9020";

            _currentActionCost = numericCost;

            if (panelRoot != null) panelRoot.SetActive(true);
        }

        public void SetupActionButton(UnityEngine.Events.UnityAction action)
        {
            if (actionButton != null)
            {
                actionButton.onClick.RemoveAllListeners();
                actionButton.onClick.AddListener(action);
            }
        }

        public void Hide()
        {
            if (panelRoot != null) panelRoot.SetActive(false);
            _currentActionCost = -1;
        }
    }
}
