using InGame.Model;
using InGame.View;
using UnityEngine;

namespace InGame.Controller
{
    /// <summary>
    /// CardController
    /// </summary>
    public class CardController : MonoBehaviour
    {
        public CardModel CardModel;
        private CardView _cardView;
        public CardMovement cardMovement;
        
        private void Awake()
        {
            _cardView = GetComponent<CardView>();
            cardMovement = GetComponent<CardMovement>();
        }

        public void Init(int cardID)
        {
            CardModel = new CardModel(cardID); 
            _cardView.Show(CardModel);
        }
        
        public void Attack(CardController targetCard)
        {
            CardModel.Attack(targetCard);
            _cardView.SetActiveSelectablePanel(false);
        }
        
        public void CheckAlive()
        {
            if (CardModel.isAlive)
            {
                _cardView.Refresh(CardModel);
            }
            else
            {
                Destroy(this.gameObject);
            }
        }
    }
}
