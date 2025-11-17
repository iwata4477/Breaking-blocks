// BlockSystem.cs  (assembly: Game.Core)
using UnityEngine;
using Game.Model;

namespace Game.Core
{
    public class BlockSystem : MonoBehaviour
    {
        [SerializeField] GameObject blockPrefab;
        [SerializeField] int rows = 5;
        [SerializeField] int cols = 8;
        [SerializeField] Vector2 startPos = new Vector2(-6.5f, 3f);
        [SerializeField] Vector2 spacing = new Vector2(1.6f, 0.7f);

        public delegate void BlockDestroyedHandler(int points);
        public event BlockDestroyedHandler OnBlockDestroyedEvent;

        void Start()
        {
            InitBlocks();
        }

        public void InitBlocks()
        {
            // 既存子を削除
            foreach (Transform t in transform) Destroy(t.gameObject);

            for (int r = 0; r < rows; r++)
            {
                for (int c = 0; c < cols; c++)
                {
                    Vector3 pos = new Vector3(startPos.x + c * spacing.x, startPos.y - r * spacing.y, 0f);
                    var go = Instantiate(blockPrefab, pos, Quaternion.identity, transform);
                    var blockComp = go.GetComponent<Block>();
                    if (blockComp != null)
                    {
                        blockComp.SetPoints((rows - r) * 10); // 高い行ほど高得点例
                        blockComp.OnDestroyed += HandleBlockDestroyed;
                    }
                }
            }
        }

        void HandleBlockDestroyed(int points)
        {
            OnBlockDestroyedEvent?.Invoke(points);
        }
    }
}
