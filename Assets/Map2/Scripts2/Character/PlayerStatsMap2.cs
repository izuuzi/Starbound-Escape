using UnityEngine;

public class PlayerStatsMap2 : MonoBehaviour
{
    [Header("Base Stats")]
    public float baseMoveSpeed = 4.0f;
    public float baseAttackSpeedMultiplier = 1.0f;
    public float baseRegenRate = 0f;

    // Tính toán động dựa trên Item nhặt được (ví dụ mẫu: runway_drive, little_nova)
    public float MoveSpeed => baseMoveSpeed * (1f + 0.15f * GetItemStack("runway_drive"));
    public float AttackSpeedMultiplier => baseAttackSpeedMultiplier * (1f + 0.12f * GetItemStack("little_nova"));
    public float RegenRate => baseRegenRate + 1f * GetItemStack("kiseki");

    [Header("Economy System")]
    public int gold = 50;

    private PlayerInventoryMap2 inventory;
    private PlayerControllerMap2 playerController;
    private float regenTimer;

    private void Awake()
    {
        inventory = GetComponent<PlayerInventoryMap2>();
        playerController = GetComponent<PlayerControllerMap2>();
    }

    private void Start()
    {
        if (UIManager.Instance != null)
        {
            UIManager.Instance.UpdatePlayerGold(gold);
        }
    }

    private void Update()
    {
        // Tự động hồi máu mỗi giây nếu máu hiện tại thấp hơn tối đa
        if (playerController != null && playerController.health < playerController.maxHealth && RegenRate > 0)
        {
            regenTimer += Time.deltaTime;
            if (regenTimer >= 1f)
            {
                playerController.ChangeHealth(Mathf.RoundToInt(RegenRate));
                regenTimer = 0f;
            }
        }
    }

    public int GetItemStack(string id)
    {
        return inventory != null ? inventory.GetItemStack(id) : 0;
    }

    public void UpdateStats()
    {
        Debug.Log($"[Stats Map 2] MoveSpeed={MoveSpeed}, AttackSpeedMultiplier={AttackSpeedMultiplier}, RegenRate={RegenRate}");
    }

    public void AddMoney(int amount)
    {
        gold += amount;
        if (amount > 0 && GameManager.Instance != null)
        {
            GameManager.Instance.totalGoldCollected += amount;
        }

        if (UIManager.Instance != null)
        {
            UIManager.Instance.UpdatePlayerGold(gold);
        }
    }

    public bool SpendMoney(int amount)
    {
        if (gold >= amount)
        {
            gold -= amount;
            if (UIManager.Instance != null)
            {
                UIManager.Instance.UpdatePlayerGold(gold);
            }
            return true;
        }
        return false;
    }
}