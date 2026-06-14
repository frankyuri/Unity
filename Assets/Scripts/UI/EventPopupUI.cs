using UnityEngine;
using UnityEngine.UI;
using TMPro;

namespace UndergroundCatEmpire
{
    public class EventPopupUI : MonoBehaviour
    {
        [SerializeField] private TMP_Text titleText;
        [SerializeField] private TMP_Text descriptionText;
        [SerializeField] private Button option1Button;
        [SerializeField] private TMP_Text option1Text;
        [SerializeField] private Button option2Button;
        [SerializeField] private TMP_Text option2Text;
        [SerializeField] private GameObject popupRoot;

        public void SetOption1Interactable(bool interactable)
        {
            if (option1Button != null) option1Button.interactable = interactable;
        }

        public void ShowEvent(string title, string description, string opt1, UnityEngine.Events.UnityAction action1, string opt2, UnityEngine.Events.UnityAction action2)
        {
            if (titleText != null) titleText.text = title;
            if (descriptionText != null) descriptionText.text = description;
            
            if (option1Text != null) option1Text.text = opt1;
            if (option1Button != null)
            {
                option1Button.interactable = true; // reset
                option1Button.gameObject.SetActive(true);
                option1Button.onClick.RemoveAllListeners();
                option1Button.onClick.AddListener(action1);
                option1Button.onClick.AddListener(Hide);
            }

            if (option2Button != null)
            {
                option2Button.interactable = true; // reset
                if (string.IsNullOrEmpty(opt2))
                {
                    option2Button.gameObject.SetActive(false);
                }
                else
                {
                    option2Button.gameObject.SetActive(true);
                    if (option2Text != null) option2Text.text = opt2;
                    option2Button.onClick.RemoveAllListeners();
                    option2Button.onClick.AddListener(action2);
                    option2Button.onClick.AddListener(Hide);
                }
            }

            if (popupRoot != null) popupRoot.SetActive(true);
        }

        public void Hide()
        {
            if (popupRoot != null) popupRoot.SetActive(false);
        }
    }
}
