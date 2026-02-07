using UnityEngine;

public class CollisionHandler : MonoBehaviour
{
    // 1. Xử lý va chạm vật lý (Collision) - Cảm giác bị chặn lại
    private void OnCollisionEnter2D(Collision2D collision)
    {
        // Kiểm tra xem thứ mình chạm vào có tên là "Obstacle" không
        Debug.Log("Đã va chạm vật lý với: " + collision.gameObject.name);
    }

    // 2. Xử lý vùng kích hoạt (Trigger) - Đi xuyên qua
    private void OnTriggerEnter2D(Collider2D other)
    {
        // Thường dùng cho vật phẩm, vùng hồi máu, hoặc về đích
        Debug.Log("Đã đi xuyên qua vùng Trigger của: " + other.gameObject.name);

        // Ví dụ: Nếu chạm vào vàng thì biến mất (ăn vàng)
        if (other.gameObject.CompareTag("Coin"))
        {
            Destroy(other.gameObject);
        }
    }
}