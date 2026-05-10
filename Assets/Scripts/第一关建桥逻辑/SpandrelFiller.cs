using UnityEngine;

public class SpandrelFiller : MonoBehaviour
{
    [Header("系统引用")]
    public HistoryManager historyManager;

    [Header("视觉表现")]
    public GameObject fillingGraphic; // 拖入场景中的那张巨型背景图

    [Header("粗略重量配置")]
    public int baseFillWeight = 80;     // 实心填充的初始总重（没小拱时的重量）
    public int weightSavedPerArch = 20; // 场上每多一个“小拱”,扣除多少重量

    [Header("状态监控")]
    public bool hasFilled = false;
    private int currentAddedWeight = 0;

    public void AutoFillSpandrel()
    {
        if (hasFilled) ClearPreviousFill();

        int smallArchCount = 0;

        // 1. 数一数场上有几个小拱
        foreach (var stone in historyManager.placedStones)
        {
            StoneProperty prop = stone.GetComponent<StoneProperty>();
            if (prop != null && (prop.stoneType == "小拱石" || prop.stoneType == "小青石"))
            {
                smallArchCount++;
            }
        }

        // 2. 算重量：基础重量 - (小拱数量 * 减重值),最低不小于0
        currentAddedWeight = Mathf.Max(0, baseFillWeight - (smallArchCount * weightSavedPerArch));

        if (historyManager != null)
        {
            historyManager.currentTotalWeight += currentAddedWeight;
            historyManager.OnWeightChanged?.Invoke(historyManager.currentTotalWeight);
        }

        // 3. 视觉显现！(镂空完全交给石头自带的 Mask 去处理)
        if (fillingGraphic != null) fillingGraphic.SetActive(true);

        hasFilled = true;
        Debug.Log($"【施工队】填充完毕！检测到小拱数量：{smallArchCount},填充附加重量：{currentAddedWeight}");
    }

    public void ClearPreviousFill()
    {
        if (!hasFilled) return;

        if (fillingGraphic != null) fillingGraphic.SetActive(false);

        if (historyManager != null)
        {
            historyManager.currentTotalWeight -= currentAddedWeight;
            historyManager.OnWeightChanged?.Invoke(historyManager.currentTotalWeight);
        }

        currentAddedWeight = 0;
        hasFilled = false;
    }
}