// UIManager.cs  (assembly: Game.Presentation)
using UnityEngine;
using UnityEngine.UI;

namespace Game.Presentation
{
    public class UIManager : MonoBehaviour
    {
        [SerializeField] Text scoreText;
        [SerializeField] Text livesText;
        [SerializeField] GameObject gameOverRoot;
        [SerializeField] GameObject gameClearRoot;

        void Start()
        {
            if (gameOverRoot != null) gameOverRoot.SetActive(false);
            if (gameClearRoot != null) gameClearRoot.SetActive(false);
        }

        public void UpdateScore(int score)
        {
            if (scoreText != null) scoreText.text = $"SCORE: {score}";
        }

        public void UpdateLives(int lives)
        {
            if (livesText != null) livesText.text = $"LIVES: {lives}";
        }

        public void ShowGameOver()
        {
            if (gameOverRoot != null) gameOverRoot.SetActive(true);
        }

        public void ShowGameClear()
        {
            if (gameClearRoot != null) gameClearRoot.SetActive(true);
        }
    }
}
