using UnityEngine;
using TMPro;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class UIManager : MonoBehaviour
{
    [Header("系统引用")]
    // 负责实际生成石头的建造者
    public StoneBuilder stoneBuilder;
    // 负责记录重量和历史的库管员
    public HistoryManager historyManager;
    // 负责算分和检测缝隙的裁判
    public ScoreManager scoreManager;
    // 负责统筹全局过关条件的大管家
    public LevelManager levelManager;

    [Header("UI 文本")]
    // 屏幕上显示“当前重量”的文字框
    public TextMeshProUGUI weightDisplayText;
    // 屏幕上显示“当前得分”的文字框
    public TextMeshProUGUI scoreDisplayText;

    [Header("新增：任务与画像 UI")]
    public Image taskPortraitImage;      // 左上角画像图标
    public TextMeshProUGUI taskRequirementText; // 右侧：过关任务文字 (总重/分数)
    public GameObject materialDetailPanel; // 点击画像后弹出的详细介绍面板
    //public TextMeshProUGUI materialDetailText; // 介绍面板里的科普文字内容

    [Header("新增：提示系统")]
    public GameObject hintPanel;        // 点击提示按钮弹出的气泡
    public TextMeshProUGUI hintText;    // 气泡里的文字

    [Header("桥灵剧情面板 ")]
    public GameObject bridgeSpiritPanel;    // 桥灵对话框（用于开场和结算）
    public TextMeshProUGUI bridgeSpiritText;// 桥灵说的话
    public GameObject[] spiritButtons;      // 0:开场[愿意]按钮, 1:失败[重试]按钮, 2:成功[去装饰/下一关]按钮

    [Header("装饰模式组件")]
    public GameObject buildMaterialsBar;  // 建造材料栏
    public GameObject decorMaterialsBar;  // 装饰材料栏
    public GameObject finishDecorButton;  // “大功告成”按钮
    [Header("翻页特效")]
    public GameObject pageTurnOverlay;    // 翻页遮罩图片 (Image)
    //public GameObject bookStoryPanel;       // 古书背景面板
    //public TextMeshProUGUI bookStoryText;   // 古书上的字

    [Header("结算过场动画系统")]
    public GameObject cutscenePanel;       // 过场动画的整屏底板
    public Image cutsceneDisplay;          // 专门用来显示过场图的组件
    private int currentCutsceneIndex = 0;  // 记录当前播到第几张图

    [Header("重量进度条设置")]
    public Image weightFillImage;    // 拖入刚才那个 FillArea
    public Color normalColor = Color.white; // 正常时的颜色
    public Color overflowColor = Color.red; // 超重时的颜色
    // --- 核心方法 1：初始化关卡 UI 文字 ---
    // 这个方法由 FlowController 在“正式建造”阶段调用
    public void InitializeLevelUI(LevelConfig config)
    {
        // 1. 设置左上角头像
        if (taskPortraitImage != null) taskPortraitImage.sprite = config.taskPortrait;

        // 2. 设置右侧任务要求 (总重 <= X, 分数 > 60)
        if (taskRequirementText != null)
        {
            taskRequirementText.text = $"任务目标：\n1. 总重量 ≤ {config.maxAllowedWeight}石\n2. 匹配分 > {config.passScore}分";
        }

        // 3. 预存提示文字内容,但先不显示
        if (hintText != null) hintText.text = config.levelTipText;
        if (hintPanel != null) hintPanel.SetActive(false);
        materialDetailPanel.SetActive(false);
    }

    // --- 核心方法 2：画像点击逻辑 (查看材料介绍) ---
    public void OnPortraitClicked()
    {
        materialDetailPanel.SetActive(true);
        // 这里我们可以遍历 Config 里的 availableMaterials,拼接出一段长文本
        //string info = "【本关建材图鉴】\n\n";
        //foreach (var mat in levelManager.currentConfig.availableMaterials)
        //{
        //    info += $"● {mat.materialName} ({mat.description})\n\n";
        //}
        //materialDetailText.text = info;
    }

  
    // 功能 3：当玩家点击“关闭图鉴”按钮时执行
    public void CloseMaterialDetail()
    {
        if (materialDetailPanel != null) materialDetailPanel.SetActive(false);
    }

    // 功能 4：当玩家点击底部“提示”按钮时执行
    public void ToggleHint()
    {
        // !activeSelf 的意思是：如果是关的就打开,如果是开的就关上
        if (hintPanel != null) hintPanel.SetActive(!hintPanel.activeSelf);
    }
    void Start()
    {
        // 游戏刚开始时,给库管员和裁判戴上“监听耳机”
        if (historyManager != null)
        {
            // 当重量发生变化时,自动调用 UpdateWeightText 更新屏幕文字
            historyManager.OnWeightChanged += UpdateWeightDisplay;
            UpdateWeightText(0); // 初始重量显示 0
            

        }
        if (scoreManager != null)
        {
            // 当分数发生变化时,自动调用 UpdateScoreText 更新屏幕文字
            scoreManager.OnScoreChanged += UpdateScoreText;
            UpdateScoreText(100); // 初始分数显示 100
        }
    }

    void OnDestroy()
    {
        // 当这个 UI 脚本被销毁时,拔掉监听耳机,防止内存泄漏（报错）
        if (historyManager != null) historyManager.OnWeightChanged -= UpdateWeightText;
        if (scoreManager != null) scoreManager.OnScoreChanged -= UpdateScoreText;
    }

    // 实际修改重量 UI 文字的方法
    private void UpdateWeightText(int newWeight)
    {
        if (weightDisplayText != null) weightDisplayText.text = "当前总重量: " + newWeight + "石";
    }

    // 实际修改分数 UI 文字的方法
    private void UpdateScoreText(int newScore)
    {
        if (scoreDisplayText != null) scoreDisplayText.text = "当前得分: " + newScore;
    }

    // --- 【核心修改：全新的通用生成接口】 ---
    // 这个方法专门绑定给 UI 上的各种材料按钮。
    // 参数 stonePrefab 是你在 Unity 面板里手动拖入的预制体。
    public void SpawnMaterial(GameObject stonePrefab)
    {
        // 只要你拖了东西进来,就命令 Builder 在鼠标位置生成它
        if (stonePrefab != null)
        {
            stoneBuilder.SpawnStoneForDragging(stonePrefab);
        }
    }

    
    // 绑定给【试试水】按钮
    public void OnTestButtonClicked()
    {
        SpandrelFiller filler = FindObjectOfType<SpandrelFiller>();
        if (filler != null && !filler.hasFilled)
        {
            // 完美复用你现有的面板逻辑！
            bridgeSpiritPanel.SetActive(true);
            bridgeSpiritText.text = " 慢着,桥背尚未填充碎石,此时放水,桥基必散。请先点击下方的【填充拱背】.";

            if (spiritButtons != null && spiritButtons.Length >= 3)
            {
                spiritButtons[0].SetActive(false); // 隐藏【愿意】
                spiritButtons[1].SetActive(true);  // 显示【重试】（让玩家退回去点填充）
                spiritButtons[2].SetActive(false); // 隐藏【下一关】
            }
            return; // 【核心拦截】：直接 return 结束方法,绝对不呼叫大管家算分！
        }
        if (stoneBuilder.IsDragging()) stoneBuilder.CancelCurrentDragging();
        stoneBuilder.DeselectStone();

        if (levelManager != null)
        {
            string msg;
            bool isSuccess = levelManager.EvaluateLevel(out msg); // 呼叫大管家算分要台词

            // 弹出桥灵面板,填入结果台词
            bridgeSpiritPanel.SetActive(true);
            bridgeSpiritText.text = " " + msg;

            // 控制按钮显示：隐藏【愿意】,根据成败显示【重试】或【去装饰】
            if (spiritButtons != null && spiritButtons.Length >= 3)
            {
                spiritButtons[0].SetActive(false);
                spiritButtons[1].SetActive(!isSuccess);
                spiritButtons[2].SetActive(isSuccess);
            }
        }
    }
    // ==========================================
    // 新增功能：供 FlowController 在开场时调用桥灵
    // ==========================================
    public void ShowOpeningSpirit(string text)
    {
        bridgeSpiritPanel.SetActive(true);
        bridgeSpiritText.text = " " + text;

        // 0:愿意, 1:重试, 2:下一关
        if (spiritButtons != null && spiritButtons.Length >= 3)
        {
            spiritButtons[0].SetActive(true);  // 只显示【愿意】按钮
            spiritButtons[1].SetActive(false);
            spiritButtons[2].SetActive(false);
        }
    }

    // 关闭桥灵面板
    public void HideSpiritPanel()
    {
        bridgeSpiritPanel.SetActive(false);
    }
    // 绑定给【删除】按钮
    public void OnDeleteClicked()
    {
        // 如果玩家手里正拿着石头,点删除等于“我不放了,取消生成”
        if (stoneBuilder.IsDragging()) stoneBuilder.CancelCurrentDragging();
        // 如果玩家用鼠标选中了地上的某块石头,点删除就让库管员把它彻底抹除（并退分退重量）
        else if (stoneBuilder.selectedStone != null)
        {
            historyManager.RemoveSpecificStone(stoneBuilder.selectedStone);
            stoneBuilder.DeselectStone(); // 删完后清理空选中的状态
        }
    }
    // ==========================================
    // 【核心新增】：专门绑定给桥灵面板上的【重试】按钮
    // ==========================================
    public void OnRetryClicked()
    {
        // 1. 关掉失败提示弹窗
        HideSpiritPanel();

        // 2. 强制让后台裁判把计分板清零（恢复满分）
        if (scoreManager != null)
        {
            scoreManager.ResetScore();
        }

        // 3. 【视觉修复】：强制刷新 UI 文本！让玩家看到满血的 100 分，重振旗鼓。
        // 调用你本脚本里自带的私有更新方法
        UpdateScoreText(100);
    }
    // 核心功能：进入装饰模式
    public void EnterDecorationMode()
    {
        // 1. 关闭结算对话框
        HideSpiritPanel();

        // 2. 隐藏左上角画像、右上角任务、以及建造栏
        if (taskPortraitImage != null) taskPortraitImage.gameObject.SetActive(false);
        if (taskRequirementText != null) taskRequirementText.gameObject.SetActive(false);
        if (buildMaterialsBar != null) buildMaterialsBar.SetActive(false);

        // 3. 弹出装饰栏和最后的确认按钮
        if (decorMaterialsBar != null) decorMaterialsBar.SetActive(true);
        if (finishDecorButton != null) finishDecorButton.SetActive(true);

        Debug.Log("【系统】已进入装饰模式。装饰物重量为0,不参与计分。");
    }

    // 绑定给装饰模式的【大功告成】按钮，或者其他关卡的【下一关】按钮
    public void OnFinalVictoryClicked()
    {
        // 1. 隐藏装饰界面的 UI，保证过场画面干净
        if (decorMaterialsBar != null) decorMaterialsBar.SetActive(false);
        if (finishDecorButton != null) finishDecorButton.SetActive(false);
        HideSpiritPanel();

        // 2. 检查大管家手里有没有配置结算图片
        if (LevelManager.Instance != null &&
            LevelManager.Instance.currentConfig.settlementCutscenes != null &&
            LevelManager.Instance.currentConfig.settlementCutscenes.Length > 0)
        {
            // 有图片，启动 PPT 播放模式
            currentCutsceneIndex = 0;
            if (cutscenePanel != null) cutscenePanel.SetActive(true);
            if (cutsceneDisplay != null) cutsceneDisplay.sprite = LevelManager.Instance.currentConfig.settlementCutscenes[0];
        }
        else
        {
            // 没配图片，直接触发翻页加载下一关
            StartCoroutine(PageTurnAndLoadNextScene());
        }
    }

    // 绑定给过场面板，玩家点击屏幕就看下一张
    public void OnCutsceneClicked()
    {
        currentCutsceneIndex++;

        // 触发你刚做好的翻页音效
        if (AudioManager.Instance != null) AudioManager.Instance.PlayClickSFX();

        if (currentCutsceneIndex < LevelManager.Instance.currentConfig.settlementCutscenes.Length)
        {
            // 还没播完，换下一张图
            cutsceneDisplay.sprite = LevelManager.Instance.currentConfig.settlementCutscenes[currentCutsceneIndex];
        }
        else
        {
            // 播完了，关掉全屏面板，触发翻页加载下一关
            if (cutscenePanel != null) cutscenePanel.SetActive(false);
            StartCoroutine(PageTurnAndLoadNextScene());
        }
    }
    // 3. 【核心】翻页协程与场景加载（带最终关卡安全检测）
    private System.Collections.IEnumerator PageTurnAndLoadNextScene()
    {
        if (pageTurnOverlay != null)
        {
            pageTurnOverlay.SetActive(true);
            RectTransform rect = pageTurnOverlay.GetComponent<RectTransform>();

            // 翻页动画：宽度从 0 变到 1
            float timer = 0f;
            while (timer < 1f)
            {
                timer += Time.deltaTime * 1.5f;
                rect.localScale = new Vector3(timer, 1, 1);
                yield return null;
            }
        }

        // ==========================================
        // 【核心修改】：智能判断是否为最后一关
        // ==========================================
        int currentSceneIndex = SceneManager.GetActiveScene().buildIndex;
        int totalScenes = SceneManager.sceneCountInBuildSettings; // 获取总场景数

        // 如果 当前索引 + 1 小于 总场景数，说明后面还有关卡
        if (currentSceneIndex + 1 < totalScenes)
        {
            SceneManager.LoadScene(currentSceneIndex + 1);
        }
        else
        {
            // 已经是最后一关了！
            Debug.Log("【系统】已经是最后一关，体验结束！正在返回主菜单...");

            // 推荐做法：返回你的主界面（通常主界面在 Build Settings 里排第 0 号）
            // 如果你暂时没有主界面，可以填入当前关卡索引 currentSceneIndex，也就是重新加载本关作为循环
            SceneManager.LoadScene(0);

            // 如果你有专门的“感谢游玩”全屏 UI 面板，也可以不加载场景，直接在这里把它 SetActive(true)
        }
    }

    // --- 【全新合并的 UI 更新枢纽】 ---
    // 只要场上重量一变,库管员就会把最新的 currentWeight 传进这里
    private void UpdateWeightDisplay(int currentWeight)
    {
        // 1. 更新纯文字
        if (weightDisplayText != null)
            weightDisplayText.text = "当前总重量: " + currentWeight + "石";

        // 2. 更新进度条 (必须确保大管家和配置单已经准备好)
        if (LevelManager.Instance != null && LevelManager.Instance.currentConfig != null && weightFillImage != null)
        {
            float maxWeight = LevelManager.Instance.currentConfig.maxAllowedWeight;

            // 归一化比例计算
            float rawRatio = (float)currentWeight / maxWeight;

       
            float displayRatio = rawRatio;

            // 限制最大不超过 1.0
            weightFillImage.fillAmount = Mathf.Clamp01(displayRatio);

            // 超载变色逻辑
            if (currentWeight > maxWeight)
            {
                weightFillImage.color = overflowColor;
            }
            else
            {
                weightFillImage.color = normalColor;
            }
        }
    }
}