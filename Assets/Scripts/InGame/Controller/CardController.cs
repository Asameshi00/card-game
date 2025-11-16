using InGame.Model;
using UnityEngine;

namespace InGame.Controller
{
    /// <summary>
    /// CardController
    /// </summary>
    public class CardController : MonoBehaviour
    {
        private CardModel _cardModel;

        public void Init(int cardID)
        {
            _cardModel = new CardModel(cardID);
        }
    }
}
