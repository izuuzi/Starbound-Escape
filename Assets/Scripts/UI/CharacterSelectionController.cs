using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;

public class CharacterSelectionController : MonoBehaviour
{
    [Header("UI Toolkit References")]
    [SerializeField] private UIDocument uiDocument;
    [SerializeField] private string leftOptionName = "LeftOption";
    [SerializeField] private string rightOptionName = "RightOption";

    [Header("Scene Settings")]
    [Tooltip("Tên của scene màn chơi đầu tiên để load sau khi chọn nhân vật")]
    [SerializeField] private string firstLevelSceneName = "Map 1";

    [Header("Audio Config")]
    [SerializeField] private AudioClip clickSound;

    private VisualElement leftOption;
    private VisualElement rightOption;

    private EventCallback<ClickEvent> onLeftClick;
    private EventCallback<MouseEnterEvent> onLeftEnter;
    private EventCallback<MouseLeaveEvent> onLeftLeave;
    private EventCallback<ClickEvent> onRightClick;
    private EventCallback<MouseEnterEvent> onRightEnter;
    private EventCallback<MouseLeaveEvent> onRightLeave;

    private void OnEnable()
    {
        if (uiDocument == null)
        {
            uiDocument = GetComponent<UIDocument>();
        }

        if (uiDocument != null)
        {
            VisualElement root = uiDocument.rootVisualElement;

            leftOption = root.Q<VisualElement>(leftOptionName);
            rightOption = root.Q<VisualElement>(rightOptionName);

            if (leftOption != null)
            {
                onLeftClick = evt => ChooseAstronaut();
                onLeftEnter = evt => OnHoverEnter(leftOption);
                onLeftLeave = evt => OnHoverLeave(leftOption);

                leftOption.RegisterCallback(onLeftClick);
                leftOption.RegisterCallback(onLeftEnter);
                leftOption.RegisterCallback(onLeftLeave);
            }

            if (rightOption != null)
            {
                onRightClick = evt => ChooseBandit();
                onRightEnter = evt => OnHoverEnter(rightOption);
                onRightLeave = evt => OnHoverLeave(rightOption);

                rightOption.RegisterCallback(onRightClick);
                rightOption.RegisterCallback(onRightEnter);
                rightOption.RegisterCallback(onRightLeave);
            }
        }
    }

    private void OnDisable()
    {
        if (leftOption != null)
        {
            if (onLeftClick != null) leftOption.UnregisterCallback(onLeftClick);
            if (onLeftEnter != null) leftOption.UnregisterCallback(onLeftEnter);
            if (onLeftLeave != null) leftOption.UnregisterCallback(onLeftLeave);
        }

        if (rightOption != null)
        {
            if (onRightClick != null) rightOption.UnregisterCallback(onRightClick);
            if (onRightEnter != null) rightOption.UnregisterCallback(onRightEnter);
            if (onRightLeave != null) rightOption.UnregisterCallback(onRightLeave);
        }
    }

    private void ChooseAstronaut()
    {
        SelectCharacter(0);
    }

    private void ChooseBandit()
    {
        SelectCharacter(1);
    }

    private void SelectCharacter(int index)
    {
        PlayClickSFX();
        
        // Lưu lựa chọn (0: Phi hành gia, 1: Bandit)
        PlayerPrefs.SetInt("SelectedCharacter", index);
        PlayerPrefs.Save();

        Debug.Log($"[CharacterSelection] Đã chọn nhân vật {index} ({(index == 0 ? "Phi hành gia" : "Bandit")})");

        // Load scene chơi chính
        if (!string.IsNullOrEmpty(firstLevelSceneName))
        {
            SceneManager.LoadScene(firstLevelSceneName);
        }
        else
        {
            SceneManager.LoadScene(1); // Fallback
        }
    }

    private void OnHoverEnter(VisualElement elem)
    {
        // Phóng to nhẹ và làm nổi bật màu nền của vùng chọn
        elem.style.transformOrigin = new TransformOrigin(Length.Percent(50), Length.Percent(50));
        elem.style.scale = new Scale(new Vector3(1.02f, 1.02f, 1f));
        elem.style.backgroundColor = new StyleColor(new Color(0.15f, 0.12f, 0.25f, 0.85f)); // Làm sáng nhẹ nền
    }

    private void OnHoverLeave(VisualElement elem)
    {
        // Trả về kích thước và màu mặc định
        elem.style.scale = new Scale(new Vector3(1f, 1f, 1f));
        elem.style.backgroundColor = new StyleColor(new Color(0f, 0f, 0f, 0.75f)); // Trả về màu nền gốc (0.75 opacity)
    }

    private void PlayClickSFX()
    {
        if (AudioManager.Instance != null && clickSound != null)
        {
            AudioManager.Instance.PlaySFX2D(clickSound);
        }
    }
}
