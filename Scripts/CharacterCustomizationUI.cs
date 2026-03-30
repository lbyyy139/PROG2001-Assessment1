using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// 角色自定义UI控制器
/// 管理角色大小调整和旋转按钮
/// </summary>
public class CharacterCustomizationUI : MonoBehaviour
{
    [Header("UI引用")]
    [Tooltip("增大按钮")]
    public Button increaseSizeButton;
    
    [Tooltip("减小按钮")]
    public Button decreaseSizeButton;
    
    [Tooltip("重置大小按钮")]
    public Button resetSizeButton;
    
    [Tooltip("自动旋转按钮")]
    public Button toggleRotateButton;
    
    [Tooltip("旋转按钮文本")]
    public Text rotateButtonText;

    [Header("设置")]
    [Tooltip("自定义面板")]
    public GameObject customizationPanel;
    
    [Tooltip("打开/关闭面板的按钮")]
    public Button togglePanelButton;

    private PlayerController playerController;
    private bool isPanelVisible = true;

    void Start()
    {
        // 查找玩家控制器
        playerController = FindObjectOfType<PlayerController>();
        
        if (playerController == null)
        {
            Debug.LogError("[CharacterCustomizationUI] 找不到PlayerController！");
            return;
        }

        // 绑定按钮事件
        SetupButtons();
        
        Debug.Log("[CharacterCustomizationUI] UI初始化完成");
    }

    void SetupButtons()
    {
        if (increaseSizeButton != null)
        {
            increaseSizeButton.onClick.AddListener(OnIncreaseSize);
        }

        if (decreaseSizeButton != null)
        {
            decreaseSizeButton.onClick.AddListener(OnDecreaseSize);
        }

        if (resetSizeButton != null)
        {
            resetSizeButton.onClick.AddListener(OnResetSize);
        }

        if (toggleRotateButton != null)
        {
            toggleRotateButton.onClick.AddListener(OnToggleRotate);
        }

        if (togglePanelButton != null)
        {
            togglePanelButton.onClick.AddListener(OnTogglePanel);
        }
    }

    /// <summary>
    /// 增大角色
    /// </summary>
    public void OnIncreaseSize()
    {
        if (playerController != null)
        {
            playerController.IncreaseSize();
        }
    }

    /// <summary>
    /// 减小角色
    /// </summary>
    public void OnDecreaseSize()
    {
        if (playerController != null)
        {
            playerController.DecreaseSize();
        }
    }

    /// <summary>
    /// 重置角色大小
    /// </summary>
    public void OnResetSize()
    {
        if (playerController != null)
        {
            playerController.ResetSize();
        }
    }

    /// <summary>
    /// 切换自动旋转
    /// </summary>
    public void OnToggleRotate()
    {
        if (playerController != null)
        {
            playerController.ToggleAutoRotate();
            UpdateRotateButtonText();
        }
    }

    /// <summary>
    /// 更新旋转按钮文本
    /// </summary>
    void UpdateRotateButtonText()
    {
        if (rotateButtonText != null)
        {
            // 这里可以添加状态检查来更新文本
            rotateButtonText.text = "转动角色";
        }
    }

    /// <summary>
    /// 显示/隐藏面板
    /// </summary>
    public void OnTogglePanel()
    {
        isPanelVisible = !isPanelVisible;
        
        if (customizationPanel != null)
        {
            customizationPanel.SetActive(isPanelVisible);
        }
        
        if (togglePanelButton != null)
        {
            Text btnText = togglePanelButton.GetComponentInChildren<Text>();
            if (btnText != null)
            {
                btnText.text = isPanelVisible ? "隐藏自定义" : "显示自定义";
            }
        }
    }

    /// <summary>
    /// 显示面板
    /// </summary>
    public void ShowPanel()
    {
        isPanelVisible = true;
        if (customizationPanel != null)
        {
            customizationPanel.SetActive(true);
        }
    }

    /// <summary>
    /// 隐藏面板
    /// </summary>
    public void HidePanel()
    {
        isPanelVisible = false;
        if (customizationPanel != null)
        {
            customizationPanel.SetActive(false);
        }
    }

    void OnDestroy()
    {
        // 移除事件监听
        if (increaseSizeButton != null)
            increaseSizeButton.onClick.RemoveListener(OnIncreaseSize);
        
        if (decreaseSizeButton != null)
            decreaseSizeButton.onClick.RemoveListener(OnDecreaseSize);
        
        if (resetSizeButton != null)
            resetSizeButton.onClick.RemoveListener(OnResetSize);
        
        if (toggleRotateButton != null)
            toggleRotateButton.onClick.RemoveListener(OnToggleRotate);
        
        if (togglePanelButton != null)
            togglePanelButton.onClick.RemoveListener(OnTogglePanel);
    }
}
