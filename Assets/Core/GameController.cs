// GameController.cs  (assembly: Game.Core)
using UnityEngine;
using Game.Model;
using Game.Presentation;

namespace Game.Core
{
    public class GameController : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] PaddleSystem paddle;
        [SerializeField] BallSystem ball;
        [SerializeField] BlockSystem blockSystem;
        [SerializeField] UIManager uiManager;

        [Header("Game Settings")]
        [SerializeField] int lives = 3;

        ScoreModel scoreModel = new ScoreModel();
        int currentLives;

        void Awake()
        {
            currentLives = lives;
        }

        void Start()
        {
            if (blockSystem != null)
            {
                blockSystem.OnBlockDestroyedEvent += OnBlockDestroyed;
            }

            ResetGame();
        }

        void OnBlockDestroyed(int points)
        {
            scoreModel.AddScore(points);
            uiManager.UpdateScore(scoreModel.Score);
            // クリア判定
            if (AreAllBlocksCleared())
            {
                uiManager.ShowGameClear();
                // 次ステージ or リスタート
            }
        }

        bool AreAllBlocksCleared()
        {
            return blockSystem != null && blockSystem.transform.childCount == 0;
        }

        public void ResetGame()
        {
            scoreModel.Reset();
            currentLives = lives;
            uiManager.UpdateScore(scoreModel.Score);
            uiManager.UpdateLives(currentLives);
            blockSystem?.InitBlocks();
            PlaceBallOnPaddle();
        }

        void PlaceBallOnPaddle()
        {
            if (ball != null && paddle != null)
            {
                ball.transform.position = paddle.transform.position + Vector3.up * 0.6f;
                ball.ResetToPaddle();
            }
        }

        public void OnBallLost()
        {
            currentLives--;
            uiManager.UpdateLives(currentLives);

            if (currentLives <= 0)
            {
                uiManager.ShowGameOver();
            }
            else
            {
                // リスポーン
                PlaceBallOnPaddle();
            }
        }
    }
}
