using InGame.Model;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace InGame.View
{
    public class CardView: MonoBehaviour
    {
        [SerializeField] private TextMeshProUGUI nameText;
        [SerializeField] private TextMeshProUGUI hpText;
        [SerializeField] private TextMeshProUGUI atkText;
        [SerializeField] private TextMeshProUGUI costText;
        [SerializeField] private Image iconImage;
        [SerializeField] private GameObject selectablePanel;

        public void Show(CardModel cardModel)
        {
            nameText.text = cardModel.Name;
            hpText.text = cardModel.Hp.ToString();
            atkText.text = cardModel.Atk.ToString();
            costText.text = cardModel.Cost.ToString();
            iconImage.sprite = cardModel.Icon;
        }
        
        public void Refresh(CardModel cardModel)
        {
            hpText.text = cardModel.Hp.ToString();
            atkText.text = cardModel.Atk.ToString();
        }
        
        public void SetActiveSelectablePanel(bool isActive)
        {
            selectablePanel.SetActive(isActive);
        }
    }
}