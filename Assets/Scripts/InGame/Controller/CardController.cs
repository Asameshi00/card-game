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
        private CardModel _cardModel;
        private CardView _cardView;
        
        private void Awake()
        {
            _cardView = GetComponent<CardView>();
        }

        public void Init(int cardID)
        {
            _cardModel = new CardModel(cardID); 
            _cardView.Show(_cardModel);
        }
    }
}
