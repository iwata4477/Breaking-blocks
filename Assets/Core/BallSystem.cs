// BallSystem.cs  (assembly: Game.Core)
using UnityEngine;
using Game.Model;

namespace Game.Core
{
    [RequireComponent(typeof(Rigidbody2D))]
    public class BallSystem : MonoBehaviour
    {
        [Header("Ball")]
        [SerializeField] float initialSpeed = 6f;
        [SerializeField] Transform paddleTransform;

        Rigidbody2D rb;
        bool launched = false;

        void Awake()
        {
            rb = GetComponent<Rigidbody2D>();
            rb.linearVelocity = Vector2.zero;
        }

        void Start()
        {
            AttachToPaddle();
        }

        void Update()
        {
            if (!launched)
            {
                // ラケットの上に固定
                if (paddleTransform != null)
                {
                    transform.position = paddleTransform.position + Vector3.up * 0.6f;
                }

                if (Input.GetKeyDown(KeyCode.Space) || Input.GetMouseButtonDown(0))
                {
                    Launch();
                }
            }
        }

       public void AttachToPaddle()
{
    launched = false;
    // ここを修正
    rb.bodyType = RigidbodyType2D.Dynamic;
    rb.linearVelocity = Vector2.zero;
}

        public void Launch()
        {
            launched = true;
            // ランダムに若干角度をつける
            float angle = Random.Range(-30f, 30f) * Mathf.Deg2Rad;
            Vector2 dir = new Vector2(Mathf.Sin(angle), Mathf.Cos(angle)).normalized;
            rb.linearVelocity = dir * initialSpeed;
        }

        void OnCollisionEnter2D(Collision2D col)
        {
            // ブロックに当たった判定は BlockSystem 側で処理するか、タグで処理
            // ここでは速度正規化して常に一定の速さを保つ
            rb.linearVelocity = rb.linearVelocity.normalized * initialSpeed;
        }

        public void ResetToPaddle()
        {
            launched = false;
            rb.linearVelocity = Vector2.zero;
            // 位置は GameController が設定
        }
    }
}
