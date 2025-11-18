using InGame.Manager;
using UnityEngine;
using UnityEngine.EventSystems;

namespace InGame.Controller
{
    /// <summary>
    /// 攻撃側の処理
    /// </summary>
    public class AttackedCard : MonoBehaviour, IDropHandler
    {
        public void OnDrop(PointerEventData eventData)
        {
            // attackerカードを取得
            CardController attacker = eventData.pointerDrag.GetComponent<CardController>();
            // defenderカードを選択
            CardController defender = GetComponent<CardController>();

            if (attacker == null || defender == null)
            {
                return;
            }

            if (attacker.CardModel.canAttack)
            {
                // attackerとdefenderで攻撃処理
                GameManager.instance.CardsBattle(attacker, defender);
            }
        }
    }
}