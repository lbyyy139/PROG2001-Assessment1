using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

/// <summary>
/// 角色选择管理器
/// 管理角色预览、旋转、缩放和选择
/// </summary>
public class CharacterSelectionManager : MonoBehaviour
{
    [Header("角色预览")]
    [Tooltip("预览角色模型")]
    public Transform previewCharacter;
    
    [Tooltip("每次点击旋转角度")]
    public float rotateAngle = 45f;
    
    [Tooltip("最小缩放")]
    public float minScale = 0.3f;
    
    [Tooltip("最大缩放")]
    public float maxScale = 2f;
    
    [Tooltip("缩放步进")]
    public float scaleStep = 0.1f;

    [Header("UI按钮")]
    [Tooltip("左旋转按钮")]
    public Button rotateLeftButton;
    
    [Tooltip("右旋转按钮")]
    public Button rotateRightButton;
    
    [Tooltip("放大按钮")]
    public Button zoomInButton;
    
    [Tooltip("缩小按钮")]
    public Button zoomOutButton;
    
    [Tooltip("重置按钮")]
    public Button resetButton;
    
    [Tooltip("确认选择按钮")]
    public Button confirmButton;
    
    [Tooltip("返回按钮")]
    public Button backButton;

    [Header("信息显示")]
    [Tooltip("缩放比例文本")]
    public Text scaleText;
    
    [Tooltip("角色名称文本")]
    public Text characterNameText;

    private Vector3 originalScale;
    private Quaternion originalRotation;

    void Start()
    {
        // 保存初始状态
        if (previewCharacter != null)
        {
            originalScale = previewCharacter.localScale;
            originalRotation = previewCharacter.rotation;
        }
        else
        {
            Debug.LogError("[CharacterSelectionManager] 请设置预览角色！");
        }

        // 设置按钮事件
        SetupButtons();
        
        // 更新显示
        UpdateScaleDisplay();
        
        Debug.Log("[CharacterSelectionManager] 角色选择界面初始化完成");
    }

    void Update()
    {
        // 现在使用点击旋转，不需要持续检测
    }

    void SetupButtons()
    {
        // 旋转按钮 - 点击切换旋转状态
        if (rotateLeftButton != null)
        {
            rotateLeftButton.onClick.AddListener(OnRotateLeftClick);
        }

        if (rotateRightButton != null)
        {
            rotateRightButton.onClick.AddListener(OnRotateRightClick);
        }

        // 缩放按钮
        if (zoomInButton != null)
        {
            zoomInButton.onClick.AddListener(OnZoomIn);
        }

        if (zoomOutButton != null)
        {
            zoomOutButton.onClick.AddListener(OnZoomOut);
        }

        // 功能按钮
        if (resetButton != null)
        {
            resetButton.onClick.AddListener(OnReset);
        }

        if (confirmButton != null)
        {
            confirmButton.onClick.AddListener(OnConfirm);
        }

        if (backButton != null)
        {
            backButton.onClick.AddListener(OnBack);
        }
    }

    /// <summary>
    /// 左转按钮点击 - 旋转固定角度
    /// </summary>
    public void OnRotateLeftClick()
    {
        if (previewCharacter == null) return;
        
        // 每次点击旋转指定角度
        previewCharacter.Rotate(Vector3.up, rotateAngle, Space.World);
        Debug.Log($"[CharacterSelectionManager] 左转{rotateAngle}度");
    }

    /// <summary>
    /// 右转按钮点击 - 旋转固定角度
    /// </summary>
    public void OnRotateRightClick()
    {
        if (previewCharacter == null) return;
        
        // 每次点击旋转指定角度
        previewCharacter.Rotate(Vector3.up, -rotateAngle, Space.World);
        Debug.Log($"[CharacterSelectionManager] 右转{rotateAngle}度");
    }

    /// <summary>
    /// 放大
    /// </summary>
    public void OnZoomIn()
    {
        if (previewCharacter == null) return;

        Vector3 newScale = previewCharacter.localScale + Vector3.one * scaleStep;
        newScale = Vector3.Min(newScale, Vector3.one * maxScale);
        previewCharacter.localScale = newScale;
        
        UpdateScaleDisplay();
        Debug.Log($"[CharacterSelectionManager] 放大: {newScale.x:F2}");
    }

    /// <summary>
    /// 缩小
    /// </summary>
    public void OnZoomOut()
    {
        if (previewCharacter == null) return;

        Vector3 newScale = previewCharacter.localScale - Vector3.one * scaleStep;
        newScale = Vector3.Max(newScale, Vector3.one * minScale);
        previewCharacter.localScale = newScale;
        
        UpdateScaleDisplay();
        Debug.Log($"[CharacterSelectionManager] 缩小: {newScale.x:F2}");
    }

    /// <summary>
    /// 重置
    /// </summary>
    public void OnReset()
    {
        if (previewCharacter == null) return;

        previewCharacter.localScale = originalScale;
        previewCharacter.rotation = originalRotation;
        
        UpdateScaleDisplay();
        Debug.Log("[CharacterSelectionManager] 重置完成");
    }

    /// <summary>
    /// 确认选择 - 保存设置并进入游戏
    /// </summary>
    public void OnConfirm()
    {
        // 保存选择的角色设置
        if (previewCharacter != null)
        {
            // 计算相对于原始缩放的倍数
            float scaleMultiplier = previewCharacter.localScale.x / originalScale.x;
            PlayerPrefs.SetFloat("SelectedScale", scaleMultiplier);
            PlayerPrefs.Save();
        }

        Debug.Log("[CharacterSelectionManager] 角色选择已确认，进入游戏场景");
        
        // 加载游戏场景
        SceneManager.LoadScene("GameScene");
    }

    /// <summary>
    /// 返回主菜单
    /// </summary>
    public void OnBack()
    {
        Debug.Log("[CharacterSelectionManager] 返回主菜单");
        SceneManager.LoadScene("MenuScene");
    }

    /// <summary>
    /// 更新缩放显示
    /// </summary>
    void UpdateScaleDisplay()
    {
        if (scaleText != null && previewCharacter != null)
        {
            float percentage = (previewCharacter.localScale.x / originalScale.x) * 100f;
            scaleText.text = $"大小: {percentage:F0}%";
        }
    }

    void OnDestroy()
    {
        // 清理事件
        if (rotateLeftButton != null) rotateLeftButton.onClick.RemoveListener(OnRotateLeftClick);
        if (rotateRightButton != null) rotateRightButton.onClick.RemoveListener(OnRotateRightClick);
        if (zoomInButton != null) zoomInButton.onClick.RemoveListener(OnZoomIn);
        if (zoomOutButton != null) zoomOutButton.onClick.RemoveListener(OnZoomOut);
        if (resetButton != null) resetButton.onClick.RemoveListener(OnReset);
        if (confirmButton != null) confirmButton.onClick.RemoveListener(OnConfirm);
        if (backButton != null) backButton.onClick.RemoveListener(OnBack);
    }
}
