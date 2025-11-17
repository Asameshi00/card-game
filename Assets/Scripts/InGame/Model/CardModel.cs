using UnityEngine;

namespace InGame.Model
{
    /// <summary>
    /// CardModel
    /// </summary>
    public class CardModel
    {
        public string Name;
        public int Hp;
        public int Atk;
        public int Cost;
        public Sprite Icon;
        
        public CardModel(int cardID)
        {
            var cardEntity = Resources.Load<CardEntity>("CardEntityList/Card" + cardID);
            Name = cardEntity.name;
            Hp = cardEntity.hp;
            Atk = cardEntity.atk;
            Cost = cardEntity.cost;
            Icon = cardEntity.icon;
        }
    }
}