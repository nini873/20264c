using UnityEngine;
using System.Collections.Generic;

[CreateAssetMenu(fileName = "NewBridgePart", menuName = "GameData/BridgePart")]
public class BridgePartData : ScriptableObject
{
    public string partName;           // 构件名称 [cite: 21]
    public Sprite forceDiagram;       // 受力示意图 (A提供或你截图) [cite: 57, 59]
    public List<ForceDir> correctForceSequence; // 正确受力序列 
    public KeyCode finalPlacementKey; // 最终放置朝向键 [cite: 18, 62]
}