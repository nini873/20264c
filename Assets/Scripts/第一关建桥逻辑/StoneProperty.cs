using UnityEngine;

// 挂载到所有石块预制体上
public class StoneProperty : MonoBehaviour
{
    [Header("石块属性")]
    [Tooltip("填入：拱石 或 桥面石")]
    public string stoneType = "拱石";

    [Tooltip("拱石填10,桥面石填5")]
    public int weight = 10; // 根据文档：青石（拱石）10石,扁青石（桥面石）5石 

    [Header("动态数据 (系统自动维护,勿填)")]
    public int penaltyScore = 0; // 记录这块石头因放歪被扣了多少分,用于撤销时返还
}