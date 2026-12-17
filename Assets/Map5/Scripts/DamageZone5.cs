using UnityEngine;

public class DamageZone5 : MonoBehaviour
{
    public int damageAmount = 1;

    private void OnTriggerEnter2D(Collider2D other)
    {
        // 1. Kiểm tra tag
        if (other.CompareTag("Player"))
        {
            // 2. Tìm script điều khiển nhân vật
            PlayerController5 player = other.GetComponent<PlayerController5>();
            
            // 3. Nếu tìm thấy, gọi hàm trừ máu
            if (player != null)
            {
                player.TakeDamage(damageAmount);
                Debug.Log("Bẫy đã gây sát thương!"); // Dòng này giúp bạn kiểm tra trong Console
            }
        }
    }
}