using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.UI;
using UnityEngine.InputSystem;

public class GameManager_Map3 : MonoBehaviour
{
    public static GameManager_Map3 Instance { get; private set; }

    [Header("UI Panels Hệ Thống")]
    public GameObject victoryPanel_Map3;
    public GameObject defeatPanel_Map3;
    public GameObject pausePanel_Map3;

    [Header("UI Thống Kê Chỉ Số (TextMeshPro)")]
    public TMP_Text txtVictoryStats_Map3;
    public TMP_Text txtDefeatStats_Map3;

    [Header("Cấu Hình Ô Hiển Thị Hình Ảnh Vật Phẩm")]
    public Transform victoryItemGrid_Map3;
    public Transform defeatItemGrid_Map3;
    public GameObject itemIconPrefab_Map3;

    [Header("Hệ Thống Âm Thanh (MỚI)")]
    public AudioSource bgmAudioSource;      // Kéo thả AudioSource chuyên dùng cho nhạc nền vào đây
    public AudioClip stageThemeClip;        // File: Stage1theme.wav
    public AudioClip bossThemeClip;         // File: Boss1.wav
    public AudioClip victoryThemeClip;      // File: Win.wav
    public AudioClip defeatThemeClip;       // File: Lose.wav

    [Header("Tham Chiếu Người Chơi")]
    private PlayerControllerMap3 player_Map3;

    private float playTime = 0f;
    private bool isGameEnded = false;
    private bool isPaused = false;

    private List<Sprite> collectedItemIcons_Map3 = new List<Sprite>();

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void Start()
    {
        if (victoryPanel_Map3 != null) victoryPanel_Map3.SetActive(false);
        if (defeatPanel_Map3 != null) defeatPanel_Map3.SetActive(false);
        if (pausePanel_Map3 != null) pausePanel_Map3.SetActive(false);

        Time.timeScale = 1f;

        GameObject p = GameObject.FindGameObjectWithTag("Player");
        if (p != null) player_Map3 = p.GetComponent<PlayerControllerMap3>();

        // Tự động phát nhạc nền màn chơi lúc bắt đầu game
        if (bgmAudioSource != null && stageThemeClip != null)
        {
            bgmAudioSource.clip = stageThemeClip;
            bgmAudioSource.loop = true;
            bgmAudioSource.Play();
        }
    }

    private void Update()
    {
        if (!isGameEnded && !isPaused)
        {
            playTime += Time.deltaTime;
        }

        if (!isGameEnded && Keyboard.current != null && Keyboard.current.pKey.wasPressedThisFrame)
        {
            TogglePause_Map3();
        }
    }

    // Hàm gọi bởi Cổng dịch chuyển khi kích hoạt Boss
    public void SwitchToBossBGM_Map3()
    {
        if (bgmAudioSource != null && bossThemeClip != null && !isGameEnded)
        {
            bgmAudioSource.Stop();
            bgmAudioSource.clip = bossThemeClip;
            bgmAudioSource.loop = true;
            bgmAudioSource.Play();
        }
    }

    public void TogglePause_Map3()
    {
        isPaused = !isPaused;

        if (isPaused)
        {
            if (pausePanel_Map3 != null) pausePanel_Map3.SetActive(true);
            if (bgmAudioSource != null) bgmAudioSource.Pause();
            Time.timeScale = 0f;
        }
        else
        {
            if (pausePanel_Map3 != null) pausePanel_Map3.SetActive(false);
            if (bgmAudioSource != null) bgmAudioSource.UnPause();
            Time.timeScale = 1f;
        }
    }

    public void ResumeGame_Map3()
    {
        if (isPaused) TogglePause_Map3();
    }

    public void AddCollectedItemIcon_Map3(Sprite icon)
    {
        if (icon != null)
        {
            collectedItemIcons_Map3.Add(icon);
        }
    }

    private string FormatPlayTime(float timeInSeconds)
    {
        int minutes = Mathf.FloorToInt(timeInSeconds / 60F);
        int seconds = Mathf.FloorToInt(timeInSeconds - minutes * 60);
        return string.Format("{0:00}:{1:00}", minutes, seconds);
    }

    private string GenerateStatsText(int bossKilled)
    {
        string timeStr = FormatPlayTime(playTime);
        int kills = player_Map3 != null ? player_Map3.monstersKilledCount_Map3 : 0;
        int gold = player_Map3 != null ? player_Map3.gold : 0;
        int wood = player_Map3 != null ? player_Map3.woodCount : 0;
        int otherItems = player_Map3 != null ? player_Map3.itemsCollectedCount_Map3 : 0;

        return $"Thời gian chơi: <color=#FFC107>{timeStr}</color>\n\n" +
               $"Số quái vật đã hạ gục: <color=#FFC107>{kills}</color>\n\n" +
               $"Số boss bị hạ gục: <color=#FFC107>{bossKilled}</color>\n\n" +
               $"Số gỗ đã thu thập: <color=#FFC107>{wood}</color>\n\n" +
               $"Số vật phẩm khác đã nhặt: <color=#FFC107>{otherItems}</color>\n\n" +
               $"Tổng số tiền hiện có: <color=#FFC107>{gold}</color>";
    }

    public void TriggerVictory_Map3()
    {
        if (isGameEnded) return;
        isGameEnded = true;

        // Chuyển sang nhạc thắng lợi ngay lập tức
        if (bgmAudioSource != null && victoryThemeClip != null)
        {
            bgmAudioSource.Stop();
            bgmAudioSource.clip = victoryThemeClip;
            bgmAudioSource.loop = false;
            bgmAudioSource.Play();
        }

        StartCoroutine(VictorySequence_Coroutine());
    }

    private IEnumerator VictorySequence_Coroutine()
    {
        yield return new WaitForSeconds(2.5f);

        if (victoryPanel_Map3 != null)
        {
            victoryPanel_Map3.SetActive(true);
            Time.timeScale = 0f;

            if (txtVictoryStats_Map3 != null)
            {
                txtVictoryStats_Map3.text = GenerateStatsText(1);
            }
            PopulateItemGrid_Map3(victoryItemGrid_Map3);
        }
    }

    public void TriggerDefeat_Map3()
    {
        if (isGameEnded) return;
        isGameEnded = true;

        // Chuyển sang nhạc thất bại ngay lập tức
        if (bgmAudioSource != null && defeatThemeClip != null)
        {
            bgmAudioSource.Stop();
            bgmAudioSource.clip = defeatThemeClip;
            bgmAudioSource.loop = false;
            bgmAudioSource.Play();
        }

        StartCoroutine(DefeatSequence_Coroutine());
    }

    private IEnumerator DefeatSequence_Coroutine()
    {
        yield return new WaitForSeconds(2.0f);

        if (defeatPanel_Map3 != null)
        {
            defeatPanel_Map3.SetActive(true);
            Time.timeScale = 0f;

            if (txtDefeatStats_Map3 != null)
            {
                txtDefeatStats_Map3.text = GenerateStatsText(0);
            }
            PopulateItemGrid_Map3(defeatItemGrid_Map3);
        }
    }

    private void PopulateItemGrid_Map3(Transform gridParent)
    {
        if (gridParent == null || itemIconPrefab_Map3 == null) return;

        foreach (Transform child in gridParent)
        {
            Destroy(child.gameObject);
        }

        foreach (Sprite itemSprite in collectedItemIcons_Map3)
        {
            GameObject newIcon = Instantiate(itemIconPrefab_Map3, gridParent);
            Image imgComponent = newIcon.GetComponent<Image>();
            if (imgComponent != null)
            {
                imgComponent.sprite = itemSprite;
            }
        }
    }

    public void RetryGame_Map3()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void ExitGame_Map3()
    {
        Debug.Log("🚪 Đang thoát game...");
        Application.Quit();
    }
}