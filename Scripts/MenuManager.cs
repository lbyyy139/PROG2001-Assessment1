using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

/// <summary>
/// MenuManager - 管理菜单场景中的UI交互和场景切换
/// 用于主菜单按钮功能实现
/// </summary>
public class MenuManager : MonoBehaviour
{
    [Header("菜单按钮")]
    [Tooltip("开始游戏按钮")]
    public Button startButton;
    
    [Tooltip("游戏说明按钮")]
    public Button instructionsButton;
    
    [Tooltip("返回按钮")]
    public Button backButton;
    
    [Tooltip("退出游戏按钮")]
    public Button quitButton;

    [Header("面板引用")]
    [Tooltip("主菜单面板")]
    public GameObject mainMenuPanel;
    
    [Tooltip("说明面板")]
    public GameObject instructionsPanel;

    [Header("场景设置")]
    [Tooltip("角色选择场景名称")]
    public string characterSelectionSceneName = "CharacterSelectionScene";
    
    [Tooltip("游戏场景名称")]
    public string gameSceneName = "GameScene";

    void Start()
    {
        // 绑定按钮事件
        if (startButton != null)
            startButton.onClick.AddListener(StartGame);
        
        if (instructionsButton != null)
            instructionsButton.onClick.AddListener(ShowInstructions);
        
        if (backButton != null)
            backButton.onClick.AddListener(ShowMainMenu);
        
        if (quitButton != null)
            quitButton.onClick.AddListener(QuitGame);

        // 初始显示主菜单
        ShowMainMenu();
    }

    /// <summary>
    /// 开始游戏 - 先跳转到角色选择界面
    /// </summary>
    public void StartGame()
    {
        Debug.Log("开始游戏，跳转到角色选择界面: " + characterSelectionSceneName);
        SceneManager.LoadScene(characterSelectionSceneName);
    }

    /// <summary>
    /// 显示游戏说明面板
    /// </summary>
    public void ShowInstructions()
    {
        Debug.Log("显示游戏说明");
        if (mainMenuPanel != null)
            mainMenuPanel.SetActive(false);
        if (instructionsPanel != null)
            instructionsPanel.SetActive(true);
    }

    /// <summary>
    /// 返回主菜单面板
    /// </summary>
    public void ShowMainMenu()
    {
        Debug.Log("返回主菜单");
        if (mainMenuPanel != null)
            mainMenuPanel.SetActive(true);
        if (instructionsPanel != null)
            instructionsPanel.SetActive(false);
    }

    /// <summary>
    /// 退出游戏
    /// </summary>
    public void QuitGame()
    {
        Debug.Log("退出游戏");
        #if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
        #else
            Application.Quit();
        #endif
    }

    void OnDestroy()
    {
        // 移除事件监听
        if (startButton != null)
            startButton.onClick.RemoveListener(StartGame);
        if (instructionsButton != null)
            instructionsButton.onClick.RemoveListener(ShowInstructions);
        if (backButton != null)
            backButton.onClick.RemoveListener(ShowMainMenu);
        if (quitButton != null)
            quitButton.onClick.RemoveListener(QuitGame);
    }
}
