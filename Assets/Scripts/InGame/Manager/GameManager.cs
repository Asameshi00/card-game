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
            /* 場にカードを出す */
            // 手札のカードリストを取得
            CardController[] handCardList = enemyHandTransform.GetComponentsInChildren<CardController>();
            // 場に出すカードを選択
            CardController card = handCardList[0];
            // カードを移動
            card.cardMovement.SetCardTransform(enemyFieldTransform);
            
            /* 攻撃　*/
            // フィールドのカードリストを取得
            // attackerカードを選択
            CardController[] enemyFieldCardList = enemyFieldTransform.GetComponentsInChildren<CardController>();
            CardController attacker = enemyFieldCardList[0];
            // defenderカードを選択
            CardController[] playerFieldCardList = playerFieldTransform.GetComponentsInChildren<CardController>();
            CardController defender = playerFieldCardList[0];
            // attackerとdefenderで攻撃処理
            CardsBattle(attacker, defender);
            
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
