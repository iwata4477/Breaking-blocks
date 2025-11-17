// PaddleSystem.cs  (assembly: Game.Core)
using UnityEngine;

namespace Game.Core
{
    public class PaddleSystem : MonoBehaviour
    {
        [Header("Movement")]
        [SerializeField] float speed = 10f;
        [SerializeField] float clampX = 7.5f; // 画面端の制限

        void Update()
        {
            float input = Input.GetAxis("Horizontal"); // -1..1
            Move(input);
        }

        public void Move(float input)
        {
            if (Mathf.Abs(input) < 0.01f) return;
            var pos = transform.position;
            pos.x += input * speed * Time.deltaTime;
            pos.x = Mathf.Clamp(pos.x, -clampX, clampX);
            transform.position = pos;
        }
    }
}
