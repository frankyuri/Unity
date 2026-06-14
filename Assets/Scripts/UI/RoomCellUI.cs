using UnityEngine;
using UnityEngine.UI;
using TMPro;

namespace UndergroundCatEmpire
{
    public class RoomCellUI : MonoBehaviour
    {
        [SerializeField] private TMP_Text roomNameText;
        [SerializeField] private TMP_Text roomLevelText;
        [SerializeField] private TMP_Text roomEffectText;
        [SerializeField] private Image backgroundImage;
        [SerializeField] private Button cellButton;

        private int cellIndex;

        private void Awake()
        {
            cellIndex = transform.GetSiblingIndex();
            if (cellButton != null)
            {
                cellButton.onClick.AddListener(OnCellClicked);
            }
        }

        public void Setup(int index)
        {
            if (cellIndex != index)
            {
                Debug.LogWarning($"[RoomCellUI] Setup cell index mismatch: SiblingIndex={cellIndex}, SetupIndex={index}. Using SiblingIndex.");
            }
        }

        public void UpdateDisplay(string name, string level, string effect)
        {
            if (roomNameText != null)
                roomNameText.text = name;
            if (roomLevelText != null)
                roomLevelText.text = level;
            if (roomEffectText != null)
                roomEffectText.text = effect;
        }

        public void SetLocked(int unlockCost)
        {
            if (roomNameText != null)
                roomNameText.text = "鎖定";
            if (roomLevelText != null)
                roomLevelText.text = $"解鎖：{unlockCost} 罐罐";
            if (roomEffectText != null)
                roomEffectText.text = "";
        }

        public void SetEmpty()
        {
            if (roomNameText != null)
                roomNameText.text = "空地";
            if (roomLevelText != null)
                roomLevelText.text = "點擊建造";
            if (roomEffectText != null)
                roomEffectText.text = "";
        }

        public void SetSelected(bool selected)
        {
            if (backgroundImage != null)
            {
                backgroundImage.color = selected
                    ? new Color(1f, 0.8f, 0.2f, 1f)
                    : new Color(0.3f, 0.3f, 0.3f, 0.5f);
            }
        }

        private void OnCellClicked()
        {
            if (GameManager.Instance != null && GameManager.Instance.UIMgr != null)
            {
                GameManager.Instance.UIMgr.OnCellClicked(cellIndex);
            }
        }
    }
}
