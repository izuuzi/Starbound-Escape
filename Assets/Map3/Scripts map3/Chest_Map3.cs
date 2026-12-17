using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections.Generic;

public class Chest_Map3 : MonoBehaviour
{
    [Header("Cấu hình Kinh tế")]
    public int openCost = 25;

    [Header("Danh sách vật phẩm theo cấp độ")]
    public GameObject[] whiteItems_Map3;
    public GameObject[] blueItems_Map3;
    public GameObject[] redItems_Map3;

    [Header("Cấu hình Vị trí xuất hiện")]
    public Transform spawnPoint;
    public float popForceY = 6f;

    [Header("Hệ Thống Âm Thanh Môi Trường (MỚI)")]
    public AudioSource sfxAudioSource;       // Kéo thả AudioSource 3D của Rương vào đây
    public AudioClip openChestSound;         // File: BONUS.wav

    private Animator animator;
    private bool isPlayerInRange = false;
    private bool isOpened = false;
    private PlayerControllerMap3 player;

    void Start()
    {
        animator = GetComponent<Animator>();
    }

    void Update()
    {
        if (isPlayerInRange && !isOpened && Keyboard.current.fKey.wasPressedThisFrame)
        {
            if (player != null && player.gold >= openCost)
            {
                OpenChest();
            }
            else if (player != null)
            {
                player.ShowGlobalNotification("Không đủ vàng! Cần " + openCost + " Vàng.", 2f);
            }
        }
    }

    void OpenChest()
    {
        isOpened = true;
        player.AddGold(-openCost);
        if (animator != null) animator.SetTrigger("Open");

        // Phát âm thanh khi mở rương thành công (BONUS.wav)
        if (sfxAudioSource != null && openChestSound != null)
        {
            sfxAudioSource.PlayOneShot(openChestSound);
        }

        SpawnGuaranteedItems_Map3();

        if (player != null) player.HideInteractionPrompt();
    }

    void SpawnGuaranteedItems_Map3()
    {
        if (spawnPoint == null) return;

        List<GameObject[]> allCategories = new List<GameObject[]> { whiteItems_Map3, blueItems_Map3, redItems_Map3 };

        foreach (var category in allCategories)
        {
            if (category != null && category.Length > 0)
            {
                GameObject randomItem = category[Random.Range(0, category.Length)];
                GameObject spawned = Instantiate(randomItem, spawnPoint.position, Quaternion.identity);

                Rigidbody2D rb = spawned.GetComponent<Rigidbody2D>();
                if (rb != null)
                {
                    rb.linearVelocity = new Vector2(Random.Range(-2f, 2f), popForceY);
                }
            }
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player") && !isOpened)
        {
            isPlayerInRange = true;
            player = collision.GetComponent<PlayerControllerMap3>();
            if (player != null) player.ShowInteractionPrompt("Nhấn F để mở rương (Tốn " + openCost + " Vàng)");
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            isPlayerInRange = false;
            if (player != null) player.HideInteractionPrompt();
            player = null;
        }
    }
}