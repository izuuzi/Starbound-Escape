using UnityEngine;
using UnityEngine.InputSystem; // Bắt buộc phải có thư viện này

public class PlayerJump5 : MonoBehaviour
{
    private Rigidbody2D rb;

    [Header("Input Action")]
    // Đổi thành InputActionReference để hiện ô chọn giống Player Controller
    public InputActionReference jumpAction; 

    [Header("Jump Settings")]
    public float jumpForce = 15f;        
    
    [Header("Ground Check")]
    public Transform groundCheck;     
    public float checkRadius = 0.3f;    
    public LayerMask whatIsGround;     

    private bool isGrounded;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        // Kiểm tra mặt đất
        isGrounded = Physics2D.OverlapCircle(groundCheck.position, checkRadius, whatIsGround);

        // Kiểm tra xem biến nhảy có dữ liệu không và nút có được bấm không
        if (jumpAction != null && jumpAction.action.WasPressedThisFrame() && isGrounded)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
        }
    }

    private void OnDrawGizmosSelected()
    {
        if (groundCheck != null)
        {
            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(groundCheck.position, checkRadius);
        }
    }
}