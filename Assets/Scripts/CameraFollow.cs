using UnityEngine;
using System.Collections; // Cần thiết để dùng Coroutine

public class CameraFollow : MonoBehaviour
{
    public Transform target;        // Kéo cầu thủ vào đây ban đầu
    public float smoothSpeed = 0.125f;
    public Vector3 offset;

    private Transform playerTransform; // Lưu lại Player gốc

    void Start()
    {
        // Lưu lại Player để sau này biết đường quay về
        playerTransform = target;

        if (offset == Vector3.zero && target != null)
        {
            offset = transform.position - target.position;
        }
    }

    void LateUpdate()
    {
        if (target == null) return;

        Vector3 desiredPosition = target.position + offset;
        // Sử dụng Time.deltaTime để độ mượt không phụ thuộc vào FPS
        Vector3 smoothedPosition = Vector3.Lerp(transform.position, desiredPosition, smoothSpeed);

        transform.position = smoothedPosition;
    }

    // --- HÀM MỚI THÊM VÀO ---

    // Hàm này để script KickSystem gọi khi sút bóng
    public void ChangeTarget(Transform newTarget, float duration)
    {
        StopAllCoroutines(); // Dừng các lệnh chờ cũ nếu có
        StartCoroutine(FollowTempTarget(newTarget, duration));
    }

    IEnumerator FollowTempTarget(Transform newTarget, float duration)
    {
        target = newTarget; // Chuyển sang nhìn bóng

        yield return new WaitForSeconds(duration); // Đợi x giây (ví dụ 2s)

        target = playerTransform; // Quay lại nhìn Player
    }
}