using System.Collections.Generic;
using UnityEngine;
using System;

// 1. 拱弧判定数据（保持不变）
[Serializable]
public class ArchData
{
    public string archName = "主拱";
    public string targetStoneType = "拱石";
    public Transform center;
    public float radius = 8.0f;
    public float tolerance = 1.0f;
    [Range(0, 180)] public float startAngle = 40f;
    [Range(0, 180)] public float endAngle = 140f;

    // 【新增】：豁免权开关！
    [Header("规则设置")]
    public bool requireGapScan = true; // 默认开启：是否在最后结算时严格扫描缝隙
    [Header("视觉显示")]
    public bool showOuterLine = true;
    public bool showInnerLine = true;
}

// 2.材料供应数据结构
[Serializable]
public class MaterialData
{
    public string materialName = "小青石"; // 材料名称
    //public Sprite icon;                    // 【新增】：在面板里拖入美术画好的 2D 图标
    //public GameObject prefab;              // 对应的 3D/2D 物理预制体
    //public int maxAmount = 24;             // 这一关最多提供多少块

    [TextArea(3, 5)]
    public string description; // 用于在左上角“任务画像”点击后,显示该材料的历史科普和重量说明
}

// 3. 装饰物解锁档位（保持不变）
[Serializable]
public class DecorationTier
{
    public int scoreThreshold = 60;
    public List<GameObject> unlockedDecorations;
}

// 【新增】：栏板与望柱的专项检测配置
[Serializable]
public class RailingCheckData
{
    public bool enableCheck = false;       // 是否开启检测（第一关关,第二关开）
    public string railingType = "石栏板";   // 栏板的材料名字
    public string pillarType = "望柱";      // 望柱的材料名字
    public float maxRailingDistance = 3.0f;// 判定距离：两个栏板隔多远之内算作“连在一起”需要望柱
    public float pillarCheckRadius = 1.0f; // 检测半径：在中间画多大的圈去捞望柱
    public int penaltyPerMissing = 5;      // 缺一个望柱扣几分
}
public class LevelConfig : MonoBehaviour
{
    [Header("关卡基础目标")]
    public int maxAllowedWeight = 180;
    public int passScore = 60;

    [Header("关卡材料库 (决定这关 UI 刷什么按钮)")]
    // 【新增】每关的材料清单,第一关填2个,第二关填4个
    public List<MaterialData> availableMaterials = new List<MaterialData>();

    [Header("关卡多段拱弧设计 (决定这关怎么计分)")]
    public List<ArchData> levelArches = new List<ArchData>();

    [Header("装饰物解锁分档")]
    public List<DecorationTier> decorationTiers = new List<DecorationTier>();

    // 【新增】：将这个配置暴露给面板
    [Header("栏板与望柱专项检测")]
    public RailingCheckData railingCheck;
    [Header("结算过场动画 (可选)")]
    public Sprite[] settlementCutscenes;

    [Header("游戏界面 UI 数据 (新增)")]
    [TextArea(5, 10)]
    public string backgroundStory;    // 关卡开始时显示的《营造录》背景故事文字

    public List<Sprite> tutorialImages; // 桥灵教学弹窗轮播的图片组

    public Sprite taskPortrait;       // 左上角显示的任务画像图片（即李春或
                                      //
                                      //
                                      //
                                      // 的头像）

    [TextArea(2, 4)]
    public string levelTipText;       // 屏幕下方“提示”按钮点击后显示的本关专属建议

    [Header("二、 桥灵台词配置")]
    [TextArea(2, 4)]
    public string bridgeSpiritOpening = "我乃桥灵,守护天下古桥。那年那日的几座古桥正待修建,你可愿随我回到过去？"; // 阶段1：开场对话

    [TextArea(2, 4)]
    public string failWeightText = "哎呀,桥太重啦！桥若太重,水必摧之,看看是不是没留小拱？"; // 结算：超重台词

    [TextArea(2, 4)]
    public string failScoreText = "桥不够稳固！请仔细检查石块之间是否有缝隙,或者漏装了栏杆。"; // 结算：低分台词

    [TextArea(2, 4)]
    public string successText = "桥稳如山！神工鬼斧！你已比肩李春！"; // 结算：通关台词
    void Start()
    {
        if (LevelManager.Instance != null)
        {
            LevelManager.Instance.LoadNewLevel(this);
        }
    }

    private void OnDrawGizmos()//在编辑器里画出拱弧的判定范围,方便设计关卡
    {
        foreach (var arch in levelArches)
        {
            if (arch.center != null)
            {
                Gizmos.color = arch.targetStoneType == "拱石" ? Color.green : Color.cyan;
                DrawGizmoArc(arch.center.position, arch.radius + arch.tolerance, arch.startAngle, arch.endAngle);
                DrawGizmoArc(arch.center.position, arch.radius - arch.tolerance, arch.startAngle, arch.endAngle);
            }
        }
    }

    private void DrawGizmoArc(Vector2 center, float radius, float startAngle, float endAngle)//在编辑器里画出一个圆弧,参数是中心点、半径、起始角度和结束角度
    {
        int segments = 30;
        float angleStep = (endAngle - startAngle) / segments;
        Vector3 previousPoint = Vector3.zero;

        for (int i = 0; i <= segments; i++)
        {
            float angle = (startAngle + i * angleStep) * Mathf.Deg2Rad;
            Vector3 currentPoint = new Vector3(center.x + Mathf.Cos(angle) * radius, center.y + Mathf.Sin(angle) * radius, 0);
            if (i > 0) Gizmos.DrawLine(previousPoint, currentPoint);
            previousPoint = currentPoint;
        }
    }
}