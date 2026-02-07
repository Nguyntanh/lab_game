using UnityEngine;

public class InteractionTester : MonoBehaviour
{
    // 1. Xử lý va chạm vật lý (Khi vật thể bị chặn lại)
    private void OnCollisionEnter(Collision collision)
    {
        // Hiển thị tên vật thể vừa đâm vào
        Debug.Log("COLLISION: Đã va chạm vật lý với " + collision.gameObject.name);

        // Bạn có thể lấy thông tin về lực va chạm
        float force = collision.relativeVelocity.magnitude;
        Debug.Log("Lực va chạm: " + force);
    }

    // 2. Xử lý vùng kích hoạt (Khi vật thể đi xuyên qua)
    private void OnTriggerEnter(Collider other)
    {
        // Hiển thị tên vùng vừa đi xuyên qua
        Debug.Log("TRIGGER: Đã đi vào vùng của " + other.gameObject.name);

        // Ví dụ: Nếu là vùng đích thì đổi màu hoặc thông báo thắng
        if (other.CompareTag("Finish"))
        {
            Debug.Log("Chúc mừng! Bạn đã về đích.");
        }
    }
}