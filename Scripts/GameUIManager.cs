using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

/// <summary>
/// GameUIManager - 游戏场景UI管理器
/// 处理暂停菜单、返回主菜单等功能
/// </summary>
public class GameUIManager : MonoBehaviour
{
    [Header("UI面板")]
    [Tooltip("暂停菜单面板")]
    public GameObject pauseMenuPanel;
    
    [Tooltip("交互提示文本")]
    public Text interactionPromptText;

    [Header("按钮")]
    [Tooltip("继续游戏按钮")]
    public Button resumeButton;
    
    [Tooltip("重新开始按钮")]
    public Button restartButton;
    
    [Tooltip("返回主菜单按钮")]
    public Button mainMenuButton;

    [Header("设置")]
    [Tooltip("菜单场景名称")]
    public string menuSceneName = "MenuScene";

    private bool isPaused = false;
    private PlayerController playerController;

    void Start()
    {
        // 查找玩家控制器
        playerController = FindObjectOfType<PlayerController>();
        
        // 初始化UI
        if (pauseMenuPanel != null)
            pauseMenuPanel.SetActive(false);
        
        if (interactionPromptText != null)
            interactionPromptText.gameObject.SetActive(false);

        // 绑定按钮事件
        if (resumeButton != null)
            resumeButton.onClick.AddListener(ResumeGame);
        
        if (restartButton != null)
            restartButton.onClick.AddListener(RestartGame);
        
        if (mainMenuButton != null)
            mainMenuButton.onClick.AddListener(ReturnToMainMenu);
    }

    void Update()
    {
        // ESC键暂停/继续
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (isPaused)
                ResumeGame();
            else
                PauseGame();
        }
    }

    /// <summary>
    /// 暂停游戏
    /// </summary>
    public void PauseGame()
    {
        isPaused = true;
        Time.timeScale = 0f;
        
        if (pauseMenuPanel != null)
            pauseMenuPanel.SetActive(true);
        
        if (playerController != null)
            playerController.UnlockCursor();
        
        Debug.Log("游戏已暂停");
    }

    /// <summary>
    /// 继续游戏
    /// </summary>
    public void ResumeGame()
    {
        isPaused = false;
        Time.timeScale = 1f;
        
        if (pauseMenuPanel != null)
            pauseMenuPanel.SetActive(false);
        
        if (playerController != null)
            playerController.LockCursor();
        
        Debug.Log("游戏继续");
    }

    /// <summary>
    /// 重新开始当前场景
    /// </summary>
    public void RestartGame()
    {
        Time.timeScale = 1f;
        SceneLoader.ReloadCurrentScene();
    }

    /// <summary>
    /// 返回主菜单
    /// </summary>
    public void ReturnToMainMenu()
    {
        Time.timeScale = 1f;
        SceneLoader.ReturnToMenu(menuSceneName);
    }

    /// <summary>
    /// 显示交互提示
    /// </summary>
    public void ShowInteractionPrompt(string prompt)
    {
        if (interactionPromptText != null)
        {
            interactionPromptText.text = prompt;
            interactionPromptText.gameObject.SetActive(true);
        }
    }

    /// <summary>
    /// 隐藏交互提示
    /// </summary>
    public void HideInteractionPrompt()
    {
        if (interactionPromptText != null)
        {
            interactionPromptText.gameObject.SetActive(false);
        }
    }

    void OnDestroy()
    {
        // 确保时间缩放恢复正常
        Time.timeScale = 1f;
        
        // 移除事件监听
        if (resumeButton != null)
            resumeButton.onClick.RemoveListener(ResumeGame);
        if (restartButton != null)
            restartButton.onClick.RemoveListener(RestartGame);
        if (mainMenuButton != null)
            mainMenuButton.onClick.RemoveListener(ReturnToMainMenu);
    }
}
