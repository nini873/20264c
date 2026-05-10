using System.Collections.Generic;
using UnityEngine;
using System;

public class HistoryManager : MonoBehaviour
{
    // 【更改1】：将 Stack 改为 List,支持任意位置的删除
    public List<GameObject> placedStones = new List<GameObject>();

    public int currentTotalWeight = 0;
    public Action<int> OnWeightChanged;

    [Header("系统引用")]
    public ScoreManager scoreManager; // 【新增】引用裁判
    public SpandrelFiller filler; // 【新增】引用填充器
    public void RecordStone(GameObject stone)
    {
        placedStones.Add(stone);

        StoneProperty prop = stone.GetComponent<StoneProperty>();
        if (prop != null)
        {
            currentTotalWeight += prop.weight;
            OnWeightChanged?.Invoke(currentTotalWeight);
        }
        if (filler != null)
        {
            if (filler.hasFilled)
                filler.AutoFillSpandrel(); // 如果已经填充过,自动重新算重并保持大图显示！
            else
                filler.ClearPreviousFill(); // 否则保持清理状态
        }
    }

    // 【更改2】：新增定点删除方法,替换掉原来的 UndoLastAction
    public void RemoveSpecificStone(GameObject stoneToRemove)
    {
        if (filler != null)
        {
            if (filler.hasFilled)
                filler.AutoFillSpandrel();
            else
                filler.ClearPreviousFill();
        }
        
        if (placedStones.Contains(stoneToRemove))
        {
            placedStones.Remove(stoneToRemove);

            // 读取被删除石块的重量,并从总重中扣除
            StoneProperty prop = stoneToRemove.GetComponent<StoneProperty>();
            if (prop != null)
            {
                currentTotalWeight -= prop.weight;
                OnWeightChanged?.Invoke(currentTotalWeight); // 通知UI更新进度条
            }
            // 2. 【新增】如果这块石头曾被扣过分,把分数还给玩家
            if (scoreManager != null && prop.penaltyScore > 0)
            {
                scoreManager.RefundScore(prop.penaltyScore);
            }
            Destroy(stoneToRemove); // 彻底销毁实体
            if (filler != null) filler.ClearPreviousFill();
        }
    }
    // 新增加的跨场景数据清零方法
    public void ResetData()
    {
        placedStones.Clear();
        currentTotalWeight = 0;
        OnWeightChanged?.Invoke(currentTotalWeight);
    }
}