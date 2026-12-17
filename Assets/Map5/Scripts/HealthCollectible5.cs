using UnityEngine;

public class HealthCollectible5 : MonoBehaviour
{
    [Header("Settings")]
    public int healthAmount = 1;
    public int sugarAmount = 1; // Số điểm Đường cộng thêm khi nhặt

    [Header("Movement")]
    public float tiltAngle = 15f;       // Góc lắc qua lại
    public float tiltSpeed = 2f;        // Tốc độ lắc
    public float floatAmplitude = 0.2f; // Độ cao lơ lửng
    public float floatFrequency = 1.0f; // Tốc độ lơ lửng

    private Vector3 startPos;
    private Quaternion startRotation;

    void Start()
    {
        startPos = transform.position;
        startRotation = transform.rotation;
    }

    void Update()
    {
        // 1. Lắc lư qua lại
        float zRotation = Mathf.Sin(Time.time * tiltSpeed) * tiltAngle;
        transform.rotation = startRotation * Quaternion.Euler(0, 0, zRotation);

        // 2. Lơ lửng lên xuống
        float newY = startPos.y + Mathf.Sin(Time.time * floatFrequency) * floatAmplitude;
        transform.position = new Vector3(transform.position.x, newY, transform.position.z);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            // Lấy script PlayerController5 từ nhân vật va chạm
            var player = other.GetComponent<PlayerController5>() ?? other.GetComponentInParent<PlayerController5>();
            
            if (player != null) 
            {
                // 1. Thực hiện hồi máu
                player.ChangeHealth(healthAmount);

                // 2. CHÍNH LÀ DÒNG NÀY: Cộng điểm Đường lên màn hình UI
                player.AddSugar(sugarAmount); 
            }

            // 3. TỰ ĐỘNG tìm LevelExit5 (Dùng FindAnyObjectByType để đúng chuẩn Unity 6 không bị lỗi đỏ)
            LevelExit5 levelManager = Object.FindAnyObjectByType<LevelExit5>();
            if (levelManager != null)
            {
                levelManager.CollectItem(); // Báo cho cửa thoát hiểm biết đã nhặt 1 bánh
            }

            // Xóa vật phẩm khỏi bản đồ
            Destroy(gameObject); 
        }
    }
}