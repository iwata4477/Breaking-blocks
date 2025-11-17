// DeathZone.cs  (assembly: Game.Core)
using UnityEngine;

namespace Game.Core
{
    public class DeathZone : MonoBehaviour
    {
        [SerializeField] GameController controller;

        void OnTriggerEnter2D(Collider2D other)
        {
            if (other.GetComponentInParent<BallSystem>() != null)
            {
                controller.OnBallLost();
                // ボールを消して再生成 or 移動
                Destroy(other.gameObject);
                // 単純に再生成したいなら GameController 側で Ball プレハブを持たせて Instantiate しても OK
            }
        }
    }
}
