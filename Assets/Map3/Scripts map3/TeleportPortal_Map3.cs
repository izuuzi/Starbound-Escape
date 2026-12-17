using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections;

public class TeleportPortal_Map3 : MonoBehaviour
{
    [Header("Cấu Hình Khoảng Cách")]
    public float interactionRadius_Map3 = 2.0f;

    [Header("Cấu Hình Hoạt Ảnh Cổng")]
    public Animator portalAnimator_Map3;
    public float delayBeforeSpawnBoss_Map3 = 1.5f;

    [Header("Cấu Hình Boss")]
    public GameObject bossPrefab_Map3;
    public Transform spawnPoint_Map3;
    public GameObject bossHealthBarUI_Map3;

    [Header("Hệ Thống Âm Thanh Môi Trường (MỚI)")]
    public AudioSource sfxAudioSource;       // Kéo thả AudioSource 3D của Cổng vào đây
    public AudioClip portalActivateSound;     // File: CAUTION.wav

    private bool isPlayerInRange = false;
    private PlayerControllerMap3 player;
    private bool isActivated = false;

    void Start()
    {
        if (portalAnimator_Map3 == null)
        {
            portalAnimator_Map3 = GetComponent<Animator>();
        }
    }

    void Update()
    {
        if (isActivated) return;

        GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
        if (playerObj != null)
        {
            float distance = Vector2.Distance(transform.position, playerObj.transform.position);

            if (distance <= interactionRadius_Map3)
            {
                if (!isPlayerInRange)
                {
                    isPlayerInRange = true;
                    player = playerObj.GetComponent<PlayerControllerMap3>();
                    if (player != null)
                    {
                        player.ShowInteractionPrompt("Nhấn F để kích hoạt Cổng Dịch Chuyển & Gọi Boss");
                    }
                }

                if (Keyboard.current.fKey.wasPressedThisFrame && player != null)
                {
                    StartCoroutine(ActivatePortalSequence_Coroutine());
                }
            }
            else
            {
                if (isPlayerInRange)
                {
                    isPlayerInRange = false;
                    if (player != null) player.HideInteractionPrompt();
                    player = null;
                }
            }
        }
    }

    private IEnumerator ActivatePortalSequence_Coroutine()
    {
        isActivated = true;
        if (player != null) player.HideInteractionPrompt();

        if (portalAnimator_Map3 != null)
        {
            portalAnimator_Map3.SetTrigger("Open");
        }

        // Phát âm thanh kích hoạt cổng dịch chuyển (CAUTION.wav)
        if (sfxAudioSource != null && portalActivateSound != null)
        {
            sfxAudioSource.PlayOneShot(portalActivateSound);
        }

        // Ra lệnh cho GameManager đổi từ nhạc nền thường sang nhạc Boss (Boss1.wav)
        if (GameManager_Map3.Instance != null)
        {
            GameManager_Map3.Instance.SwitchToBossBGM_Map3();
        }

        yield return new WaitForSeconds(delayBeforeSpawnBoss_Map3);

        if (bossHealthBarUI_Map3 != null)
        {
            bossHealthBarUI_Map3.SetActive(true);
        }

        if (bossPrefab_Map3 != null && spawnPoint_Map3 != null)
        {
            GameObject bossObj = Instantiate(bossPrefab_Map3, spawnPoint_Map3.position, Quaternion.identity);

            Golem_Map3 golemScript = bossObj.GetComponent<Golem_Map3>();
            if (golemScript != null)
            {
                golemScript.isBoss_Map3 = true;
                UnityEngine.UI.Slider fixedSlider = bossHealthBarUI_Map3.GetComponentInChildren<UnityEngine.UI.Slider>();
                if (fixedSlider != null)
                {
                    golemScript.healthSlider = fixedSlider;
                    golemScript.ResetBossHealthUI_Map3();
                }
            }
        }
    }

    public void SetFinishedState_Map3()
    {
        if (portalAnimator_Map3 != null)
        {
            portalAnimator_Map3.SetTrigger("Finish");
        }
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.cyan;
        Gizmos.DrawWireSphere(transform.position, interactionRadius_Map3);
    }
}