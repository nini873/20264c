using UnityEngine;
using System.Collections.Generic;

public class LevelManager : MonoBehaviour
{
    // 单例模式,方便全网调用
    public static LevelManager Instance;

    [Header("下属系统引用")]
    public HistoryManager historyManager;
    public ScoreManager scoreManager;
    [Header("当前关卡配置引用")]
    public LevelConfig currentConfig; // 【新增】用于给 UIManager 提供详细的文字和图片

    // 当前关卡的数据（从 LevelConfig 动态接收）
    private int currentMaxWeight;
    private int currentPassScore;
    private List<DecorationTier> currentDecorationTiers;//当前关卡的装饰物分档解锁规则
                                                        //private List<MaterialData> currentMaterials;//当前关卡的材料清单

    [Header("栏板与望柱专项检测 (决定相对结构)")]
    // 【关键修复】：必须 new 出实例,否则默认为 null 导致空指针报错！
    public RailingCheckData RailingCheck = new RailingCheckData();

    
    void Awake()
    {
        Instance = this;
    }

    public void LoadNewLevel(LevelConfig config)
    {
        Debug.Log("【大管家】收到新关卡配置,开始重置数据...");
        // ========================================================
        // 【核心修复】：跨场景后,抛弃死去的幽灵,重新绑定当前场景的新裁判和新库管！
        // ========================================================
        historyManager = FindObjectOfType<HistoryManager>();
        scoreManager = FindObjectOfType<ScoreManager>();
        currentConfig = config; // 【新增】在大管家重置数据前,先把整张配置单存下来
        currentMaxWeight = config.maxAllowedWeight;
        currentPassScore = config.passScore;
        currentDecorationTiers = config.decorationTiers;

        historyManager.ResetData();
        scoreManager.ResetScore();
        scoreManager.InitializeLevelArches(config.levelArches);

        RailingCheck = config.railingCheck; // 存下专项检测规矩

    }

    // 【修改】：融合了阶梯式拦截的全新结算逻辑
    public bool EvaluateLevel(out string finalDialogue)
    {
        // ========================================================
        // 【核心修复】：在每次重新验收工程前，强制恢复满分！
        // 确保每次点击“试试水”都是一次独立且公正的全新计算，不背历史包袱。
        // ========================================================
        if (scoreManager != null)
        {
            scoreManager.ResetScore();
        }

       
        // 1. 执行原有的扫描与扣分系统
        scoreManager.ScanGapsAndDeduct();

        if (RailingCheck.enableCheck)
        {
            Debug.Log("正在执行栏板与望柱专项检测...");
            scoreManager.ScanRailingsAndPillars(RailingCheck, historyManager.placedStones);
        }

        // 2. 统计场上的特殊石头数量（工程验收盘点）
        int smallArchCount = 0;
        int railingCount = 0;
        int pillarCount = 0;

        if (historyManager != null)
        {
            foreach (var stone in historyManager.placedStones)
            {
                StoneProperty prop = stone.GetComponent<StoneProperty>();
                if (prop != null)
                {
                    if (prop.stoneType == "小拱石") smallArchCount++;
                    if (prop.stoneType == "石栏板" || prop.stoneType == "石板栏杆" || prop.stoneType == "栏板") railingCount++;
                    if (prop.stoneType == "望柱") pillarCount++;
                }
            }
        }

        int finalWeight = historyManager.currentTotalWeight;
        int finalScore = scoreManager.currentScore;

        // 判断是否为第二关（以重量限制  为标志符）
        bool isLevel2 = (currentMaxWeight == 360);

        // ==========================================
        // 3. 阶梯式拦截：按严格的工程逻辑顺序进行拦截
        // ==========================================

        if (isLevel2)
        {
            // 拦截一：没有使用石栏板和望柱（最基础的材料缺失）
            if (railingCount == 0 || pillarCount == 0)
            {
                finalDialogue = "无栏护行,百姓焉敢过桥？加装石栏板与望柱,方可通行。";
                // 【新增】：失败吹哨
                if (AudioManager.Instance != null) AudioManager.Instance.PlaySFX(AudioManager.Instance.failPromptSound);
                return false;
            }

            // 拦截二：两侧没搭小拱（核心解谜机制缺失）
            if (smallArchCount == 0)
            {
                finalDialogue = "水不可挡,而可引。若不留小拱,洪水直冲主拱,桥必摧之。请在主拱两侧砌出小拱,让水从旁流过。";
                // 【新增】：失败吹哨
                if (AudioManager.Instance != null) AudioManager.Instance.PlaySFX(AudioManager.Instance.failPromptSound);
                return false;
            }
        }

        // 拦截三：稳固度检测（分数过低,结构偏离图纸）
        if (finalScore < currentPassScore)
        {
            // 优先使用 Config 里配好的文本
            string failScoreBase = "桥梁结构受力不均导致坍塌。" ;
            finalDialogue = $"{failScoreBase}\n(当前匹配分：{finalScore}分 / {currentPassScore}分)\n请对比虚线重新调整石块位置！";
            // 【新增】：失败吹哨
            if (AudioManager.Instance != null) AudioManager.Instance.PlaySFX(AudioManager.Instance.failPromptSound);
            return false;
        }

        // 拦截四：重量检测（小拱空间留得不够大,导致填充了太多碎石超重）
        if (finalWeight > currentMaxWeight)
        {
            Debug.Log("【大管家】重量检测未通过！当前总重：" + finalWeight + " / 限制：" + currentMaxWeight);
            
            // 优先使用 Config 里配好的文本
            string failWeightBase =  "石料过重,桥基难承。减几块青石巧妙摆放,桥自安稳。";

            if (isLevel2)
                finalDialogue = $"{failWeightBase}\n(当前总重：{finalWeight}石 / 限制：{currentMaxWeight}石)\n请多搭两肩的小拱,减少拱背的填充物！";
            else
                finalDialogue = $"{failWeightBase}\n(当前总重：{finalWeight}石 / 限制：{currentMaxWeight}石)";
            // 【新增】：失败吹哨
            if (AudioManager.Instance != null) AudioManager.Instance.PlaySFX(AudioManager.Instance.failPromptSound);
            return false;
        }

        // ==========================================
        // 4. 全部条件通过,完美通关！
        // ==========================================

        // 优先使用 Config 里的成功文本
        string successBase = string.IsNullOrEmpty(currentConfig.successText) ? "结构稳固,重量达标！恭喜你！" : currentConfig.successText;

        finalDialogue = $"{successBase}\n最终得分：{finalScore}分\n" +
                        $"解锁新的人物装饰\n";
        // 【新增】：成功吹哨
        if (AudioManager.Instance != null) AudioManager.Instance.PlaySFX(AudioManager.Instance.levelClearSound);
        return true;
    }
}