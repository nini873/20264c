using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class FlowController : MonoBehaviour
{
    [Header("大管家引用")]
    public LevelConfig currentLevelConfig;
    public UIManager uiManager; // 【新增】导演需要指挥 UIManager 弹出桥灵

    [Header("一、 古书背景界面 (原 storyPanel)")]
    public GameObject storyPanel;
    public TextMeshProUGUI storyText;

    [Header("二、 桥灵教学界面")]
    public GameObject tutorialPanel;
    public Image tutorialImageDisplay;
    private int currentTutorialIndex = 0;

    [Header("三、 正式建造界面")]
    public GameObject mainGameplayUI;

    void Start()
    {
        if (uiManager == null) uiManager = FindObjectOfType<UIManager>();
        // 游戏刚运行：把古书、教学、建造界面全藏起来
        storyPanel.SetActive(false);
        tutorialPanel.SetActive(false);
        mainGameplayUI.SetActive(false);
        // 【新增保险】：强制隐藏翻页遮罩和装饰栏,防止它们干扰第二关的开局
        if (uiManager != null)
        {
            if (uiManager.pageTurnOverlay != null) uiManager.pageTurnOverlay.SetActive(false);
            if (uiManager.decorMaterialsBar != null) uiManager.decorMaterialsBar.SetActive(false);
        }

        // 第一幕：直接呼叫 UIManager,弹出桥灵开场白！
        if (uiManager != null && currentLevelConfig != null)
        {
            uiManager.ShowOpeningSpirit(currentLevelConfig.bridgeSpiritOpening);
        }
        
    }

    // ===============================================
    // 流程流转核心：由各个面板上的按钮点击触发
    // ===============================================

    // 1. 玩家点击桥灵身上的【愿意】按钮后触发
    public void OnWillingClicked()
    {
        uiManager.HideSpiritPanel(); // 桥灵退场
        ShowStoryPanel();            // 古书登场
    }

    private void ShowStoryPanel()
    {
        storyPanel.SetActive(true);
        if (currentLevelConfig != null && storyText != null)
        {
            storyText.text = currentLevelConfig.backgroundStory; // 显示历史背景
        }
    }

    // 2. 玩家看完历史,点击古书上的【开始搭建】按钮后触发
    public void OnStartBuildingClicked()
    {
        storyPanel.SetActive(false); // 古书退场
        ShowTutorialPanel();         // 教程登场
    }

    private void ShowTutorialPanel()
    {
        if (currentLevelConfig == null || currentLevelConfig.tutorialImages.Count == 0)
        {
            StartGameplay(); // 如果这关没配图,直接开始玩
            return;
        }
        tutorialPanel.SetActive(true);
        currentTutorialIndex = 0;
        UpdateTutorialImage();
    }

    private void UpdateTutorialImage()
    {
        if (tutorialImageDisplay != null)
            tutorialImageDisplay.sprite = currentLevelConfig.tutorialImages[currentTutorialIndex];
    }

    // 3. 玩家点击教程图上的【下一页】按钮后触发
    public void OnNextTutorialClicked()
    {
        currentTutorialIndex++;
        if (currentTutorialIndex < currentLevelConfig.tutorialImages.Count)
        {
            UpdateTutorialImage(); // 看下一张图
        }
        else
        {
            tutorialPanel.SetActive(false);
            StartGameplay();       // 图看完了,正式开玩
        }
    }

    // (备用) 玩家点击教程上的【跳过】按钮
    public void EndTutorialClicked()
    {
        tutorialPanel.SetActive(false);
        StartGameplay();
    }

    // 4. 所有剧情结束,正式开始搭桥！
    private void StartGameplay()
    {
        mainGameplayUI.SetActive(true); // 唤醒材料栏、进度条
        // 通知 UIManager 初始化左上角的画像和右上角的任务
        if (uiManager != null && currentLevelConfig != null)
        {
            // 如果你的UIManager里写了InitializeGameplayUI方法,可以在这里取消注释调用
            // uiManager.InitializeGameplayUI(); 
        }
    }
}