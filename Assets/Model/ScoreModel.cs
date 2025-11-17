// ScoreModel.cs  (assembly: Game.Model)
using System;

namespace Game.Model
{
    [Serializable]
    public class ScoreModel
    {
        public int Score { get; private set; }

        public void AddScore(int points)
        {
            Score += points;
        }

        public void Reset()
        {
            Score = 0;
        }
    }
}
