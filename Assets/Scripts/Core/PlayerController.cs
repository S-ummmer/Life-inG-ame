using UnityEngine;

namespace DreamFarm.Core
{
    /// <summary>
    /// 玩家控制器 - 2D 移动和交互
    /// </summary>
    public class PlayerController : MonoBehaviour
    {
        [Header("移动设置")]
        public float moveSpeed = 5f;
        public float interactRange = 1.5f;

        [Header("引用")]
        public Rigidbody2D rb;
        public SpriteRenderer spriteRenderer;

        private Vector2 _movement;
        private bool _facingRight = true;

        private void Start()
        {
            if (rb == null)
            {
                rb = GetComponent<Rigidbody2D>();
            }
        }

        private void Update()
        {
            // 获取输入
            _movement.x = Input.GetAxisRaw("Horizontal");
            _movement.y = Input.GetAxisRaw("Vertical");

            // 翻转朝向
            if (_movement.x > 0 && !_facingRight)
            {
                Flip();
            }
            else if (_movement.x < 0 && _facingRight)
            {
                Flip();
            }
        }

        private void FixedUpdate()
        {
            // 移动
            rb.MovePosition(rb.position + _movement.normalized * moveSpeed * Time.fixedDeltaTime);
        }

        private void Flip()
        {
            _facingRight = !_facingRight;
            Vector3 scale = transform.localScale;
            scale.x *= -1;
            transform.localScale = scale;
        }

        public void Interact()
        {
            // 检测范围内的可交互物体
            Collider2D[] hits = Physics2D.OverlapCircleAll(transform.position, interactRange);

            foreach (var hit in hits)
            {
                Debug.Log($"与 {hit.name} 交互");
            }
        }
    }
}
