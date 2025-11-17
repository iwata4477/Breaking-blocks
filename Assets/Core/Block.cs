// Block.cs  (assembly: Game.Core)
using UnityEngine;

namespace Game.Core
{
    [RequireComponent(typeof(Collider2D))]
    public class Block : MonoBehaviour
    {
        [SerializeField] int points = 10;
        public System.Action<int> OnDestroyed;

        public void SetPoints(int p) => points = p;

        void OnCollisionEnter2D(Collision2D col)
        {
            // 衝突した相手が Ball なら破壊
            if (col.gameObject.GetComponentInParent<BallSystem>() != null)
            {
                DestroyBlock();
            }
        }

        void DestroyBlock()
        {
            OnDestroyed?.Invoke(points);
            Destroy(gameObject);
        }
    }
}
