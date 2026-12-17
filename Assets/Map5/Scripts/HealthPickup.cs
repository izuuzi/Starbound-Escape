using UnityEngine;

public class HealthPickup : MonoBehaviour
{
    public int healAmount = 1; // Lượng máu hồi phục
    public AudioClip pickupSound;


    [Header("Movement")]
    public float tiltAngle = 15f;    // Góc lắc (ví dụ: 15 độ)
    public float tiltSpeed = 2f;    // Tốc độ lắc
    public float floatAmplitude = 0.2f; // Biên độ lơ lửng
    public float floatFrequency = 1.0f; // Tần số lơ lửng

    private Vector3 startPos;
    private Quaternion startRotation;

    void Start()
    {
        startPos = transform.position;
        startRotation = transform.rotation;
    }

    void Update()
    {
        // 1. Lắc qua lắc lại (sử dụng Sin cho góc xoay Z)
        float zRotation = Mathf.Sin(Time.time * tiltSpeed) * tiltAngle;
        transform.rotation = startRotation * Quaternion.Euler(0, 0, zRotation);

        // 2. Lơ lửng lên xuống
        float newY = startPos.y + Mathf.Sin(Time.time * floatFrequency) * floatAmplitude;
        transform.position = new Vector3(transform.position.x, newY, transform.position.z);
    }


    private void OnTriggerEnter2D(Collider2D collision)
    {
        // Kiểm tra xem đối tượng chạm vào có phải là Player không
        if (collision.CompareTag("Player"))
        {
            PlayerController5 player = collision.GetComponent<PlayerController5>();
            
            // Nếu người chơi tồn tại và máu chưa đầy thì mới hồi
            if (player != null && player.health < player.maxHealth)
            {
                player.ChangeHealth(healAmount); // Gọi hàm hồi máu trong script của Player
                if (pickupSound != null)
                {
                    AudioSource.PlayClipAtPoint(pickupSound, transform.position);
                }
                Destroy(gameObject); // Vật phẩm biến mất sau khi nhặt
            }
        }
    }
    
}