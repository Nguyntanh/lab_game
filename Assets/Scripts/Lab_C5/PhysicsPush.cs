using UnityEngine;
using UnityEngine.InputSystem; // Bắt buộc phải có dòng này

public class PhysicsPush : MonoBehaviour
{
    [Header("Cấu hình lực")]
    public float forceAmount = 10f; // Input mới thường dùng giá trị nhỏ hơn hoặc ForceMode khác

    private Rigidbody rb;
    private bool shouldPush = false;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
    }

    void Update()
    {
        // Sử dụng Keyboard.current để kiểm tra phím Space theo Input System mới
        if (Keyboard.current != null && Keyboard.current.spaceKey.wasPressedThisFrame)
        {
            shouldPush = true;
        }
    }

    void FixedUpdate()
    {
        if (shouldPush)
        {
            // Sử dụng ForceMode.Impulse để tạo cú hích tức thì
            rb.AddForce(Vector3.right * forceAmount, ForceMode.Impulse);

            Debug.Log("Đã đẩy theo trục X bằng Input System mới!");
            shouldPush = false;
        }
    }
}