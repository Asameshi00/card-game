using InGame.Controller;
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
        public bool isAlive = true;
        public bool canAttack;
        
        public CardModel(int cardID)
        {
            var cardEntity = Resources.Load<CardEntity>("CardEntityList/Card" + cardID);
            Name = cardEntity.name;
            Hp = cardEntity.hp;
            Atk = cardEntity.atk;
            Cost = cardEntity.cost;
            Icon = cardEntity.icon;
        }
        
        private void Damage(int damage)
        {
            Hp -= damage;
            if (Hp <= 0)
            {
                Hp = 0;
                isAlive = false;
            }
        }
        
        public void Attack(CardController card)
        {
            card.CardModel.Damage(Atk);
        }
    }
}