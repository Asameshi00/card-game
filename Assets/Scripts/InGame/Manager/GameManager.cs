using InGame.Controller;
using UnityEngine;

namespace InGame.Manager
{
    public class GameManager : MonoBehaviour
    {
        [SerializeField] private CardController cardPrefab;
        [SerializeField] private Transform playerHandTransform, enemyHandTransform;
        
        private bool _isPlayerTurn;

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
                CreateCard(playerHandTransform);
                CreateCard(enemyHandTransform);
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
                CreateCard(playerHandTransform);
            }
            else
            {
                CreateCard(enemyHandTransform);
            }
            CheckTurn();
        }

        /// <summary>
        /// Playerのターン処理
        /// </summary>
        private void PlayerTurn()
        {
            Debug.Log("Player turn");
        }
        
        /// <summary>
        /// Enemyのターン処理
        /// </summary>
        private void EnemyTurn()
        {
            Debug.Log("Enemy turn");
        }
        
        /// <summary>
        /// カードの生成
        /// </summary>
        /// <param name="hand"></param>
        private void CreateCard(Transform hand)
        {
            var card = Instantiate(cardPrefab, hand, false);
            card.Init(1);
        }
    }
}
