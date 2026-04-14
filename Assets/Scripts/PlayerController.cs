using UnityEngine;

public class PlayerController : MonoBehaviour
{
    [Header("Cấu hình di chuyển")]
    public float moveSpeed = 8f;
    public float rotationSpeed = 720f;
    public Rigidbody rb;
    public Animator animator;

    [Header("Giới hạn sân bóng")]
    public float xMin, xMax;
    public float zMin, zMax;

    private Vector3 moveInput;

    void Start()
    {
    }

    void Update()
    {
        //Lấy dữ liệu phím bấm
        float moveX = Input.GetAxisRaw("Horizontal");
        float moveZ = Input.GetAxisRaw("Vertical");
        moveInput = new Vector3(moveX, 0f, moveZ).normalized;

        //Cập nhật Animation
        if (animator != null)
        {
            animator.SetBool("IsRunning", moveInput.magnitude > 0);
        }
    }

    void FixedUpdate()
    {
        //Di chuyển bằng Velocity
        Vector3 velocity = moveInput * moveSpeed;
        velocity.y = rb.linearVelocity.y;
        rb.linearVelocity = velocity;

        // Xoay nhân vật
        if (moveInput != Vector3.zero)
        {
            Quaternion targetRotation = Quaternion.LookRotation(moveInput, Vector3.up);
            transform.rotation = Quaternion.RotateTowards(transform.rotation, targetRotation, rotationSpeed * Time.fixedDeltaTime);
        }
    }

    void LateUpdate()
    {
        //Ép Player luôn ở trong sân
        Vector3 clampedPos = transform.position;
        clampedPos.x = Mathf.Clamp(clampedPos.x, xMin, xMax);
        clampedPos.z = Mathf.Clamp(clampedPos.z, zMin, zMax);

        transform.position = clampedPos;
    }
}