using UnityEngine;

namespace InGame.Model
{
    [CreateAssetMenu(fileName = "CardEntity", menuName = "Scriptable Objects/CardEntity")]
    public class CardEntity : ScriptableObject
    {
        public new string name;
        public int hp;
        public int atk;
        public int cost;
        public Sprite icon;
    }
}
