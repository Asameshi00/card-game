using System;
using System.Collections.Generic;
using InGame.Controller;
using UnityEngine;

namespace InGame.Manager
{
    public class GameManager : MonoBehaviour
    {
        [SerializeField] private CardController cardPrefab;
        [SerializeField] private Transform playerHandTransform, 
                                           playerFieldTransform,
                                           enemyHandTransform,
                                           enemyFieldTransform;
        
        private bool _isPlayerTurn;
        
        List<int> playerDeck = new List<int>() {1, 1, 2, 2};
        List<int> enemyDeck = new List<int>() {2, 1, 2, 1};
        
        /// <summary>
        /// シングルトン
        /// </summary>
        public static GameManager instance;

        private void Awake()
        {
            if (instance == null)
            {
                instance = this;
            }
        }

        private void Start()
        {
            StartGame();
        }
        
        /// <summary>
        /// ゲームスタートの処理
        /// </summary>
        private void StartGame()
        {
            SettingInitHand();
            _isPlayerTurn = true;
            CheckTurn();
        }
        
        
        /// <summary>
        /// 最初の手札を揃える
        /// </summary>
        private void SettingInitHand()
        {
            for (var i = 0; i < 3; i++)
            {
                GiveCardToHand(playerDeck, playerHandTransform);
                GiveCardToHand(enemyDeck, enemyHandTransform);
            }
        }
        
        /// <summary>
        /// 誰のターンかを確認する
        /// </summary>
        private void CheckTurn()
        {
            if (_isPlayerTurn)
            {
                PlayerTurn();
            }
            else
            {
                EnemyTurn();
            }
        }
        
        /// <summary>
        /// ターンの切り替え
        /// </summary>
        public void ChangeTurn()
        {
            _isPlayerTurn = !_isPlayerTurn;
            if (_isPlayerTurn)
            {
                GiveCardToHand(playerDeck, playerHandTransform);
            }
            else
            {
                GiveCardToHand(enemyDeck, enemyHandTransform);
            }
            CheckTurn();
        }

        /// <summary>
        /// Playerのターン処理
        /// </summary>
        private void PlayerTurn()
        {
            Debug.Log("Player turn");
            // フィールドのカードを攻撃可能にする
            CardController[] playerFieldCardList = playerFieldTransform.GetComponentsInChildren<CardController>();
            foreach (var card in playerFieldCardList)
            {
                // 攻撃可能にする
                card.SetCanAttack(true);
            }
        }
        
        /// <summary>
        /// Enemyのターン処理
        /// </summary>
        private void EnemyTurn()
        {
            Debug.Log("Enemy turn");
            
            /* 場にカードを出す */
            // 手札のカードリストを取得
            CardController[] handCardList = enemyHandTransform.GetComponentsInChildren<CardController>();
            // 場に出すカードを選択
            CardController card = handCardList[0];
            // カードを移動
            card.cardMovement.SetCardTransform(enemyFieldTransform);
            
            /* 攻撃　*/
            // フィールドのカードリストを取得
            CardController[] enemyFieldCardList = enemyFieldTransform.GetComponentsInChildren<CardController>();
            CardController[] playerFieldCardList = playerFieldTransform.GetComponentsInChildren<CardController>();
            // 攻撃可能カードを取得
            CardController[] enemyCanAttackCardList = Array.FindAll(enemyFieldCardList, c => c.CardModel.canAttack);
            
            if (enemyCanAttackCardList.Length > 0 && playerFieldCardList.Length > 0)
            {
                // attackerカードを選択
                CardController attacker = enemyFieldCardList[0];
                // defenderカードを選択
                CardController defender = playerFieldCardList[0];
                // attackerとdefenderで攻撃処理
                CardsBattle(attacker, defender);
            }
            
            ChangeTurn();
        }
        
        public void CardsBattle(CardController attacker, CardController defender)
        {
            attacker.Attack(defender);
            defender.Attack(attacker);
            // パラメータの反映
            attacker.CheckAlive();
            defender.CheckAlive();
        }

        private void GiveCardToHand(List<int> deck, Transform hand)
        {
            var cardID = deck[0];
            deck.RemoveAt(0);
            CreateCard(cardID, hand);
        }
        
        /// <summary>
        /// カードの生成
        /// </summary>
        /// <param name="hand"></param>
        private void CreateCard(int cardID, Transform hand)
        {
            var card = Instantiate(cardPrefab, hand, false);
            card.Init(1);
        }
    }
}
