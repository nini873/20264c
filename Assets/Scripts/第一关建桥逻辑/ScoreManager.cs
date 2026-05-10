using UnityEngine;
using System.Collections.Generic;
using System;

public class ScoreManager : MonoBehaviour
{
    public int currentScore = 100;
    public Action<int> OnScoreChanged;

    [Header("画线渲染设置")]
    public Material lineMaterial;
    public Color lineColor = new Color(1f, 1f, 1f, 0.5f);
    public float lineWidth = 0.05f;

    // 当前关卡的所有拱弧判定区
    private List<ArchData> activeArches = new List<ArchData>();

    [Header("缝隙配置")]
    public int penaltyPerGap = 10;//每处缝隙扣分
    public int scanResolution = 20;//扫描精度：每道弧线扫描多少个点,数值越大越精细但性能越差
    public void ResetScore()
    {
        currentScore = 100;
        OnScoreChanged?.Invoke(currentScore);
    }

    // 接收关卡数据,并生成对应的真实线段
    public void InitializeLevelArches(List<ArchData> newArches)
    {
        activeArches = newArches;

        // 清理上一个关卡留下的旧线段
        foreach (Transform child in transform)
        {
            Destroy(child.gameObject);
        }

        // 为新关卡的每一个要求画线
        foreach (var arch in activeArches)
        {
            if (arch.center != null)
            {
                if (arch.showOuterLine) CreateArcLine(arch.archName + "_Outer", arch.center.position, arch.radius + arch.tolerance, arch.startAngle, arch.endAngle);
                if (arch.showInnerLine) CreateArcLine(arch.archName + "_Inner", arch.center.position, arch.radius - arch.tolerance, arch.startAngle, arch.endAngle);
            }
        }
    }

    // 实时判定（动态匹配对应类型的拱弧）
    public void EvaluatePlacement(GameObject stone)
    {
        StoneProperty prop = stone.GetComponent<StoneProperty>();
        if (prop == null) return;

        bool isInvalid = true; // 默认假设它是错的
        Vector2 pos = stone.transform.position;

        // 遍历所有拱弧,只要它落在【任意一个】属于它该待的区域内,就算合格
        foreach (var arch in activeArches)
        {
            if (prop.stoneType == arch.targetStoneType && arch.center != null)
            {
                float dist = Mathf.Abs(Vector2.Distance(pos, arch.center.position) - arch.radius);
                if (dist <= arch.tolerance)
                {
                    isInvalid = false; // 找到了容身之所,合格！
                    break;
                }
            }
        }

        if (isInvalid)
        {
            prop.penaltyScore = 5;
            DeductScore(prop.penaltyScore);
            SpriteRenderer sr = stone.GetComponent<SpriteRenderer>();
            if (sr != null) sr.color = new Color(1f, 0.5f, 0.5f);
        }
    }

    public void ScanGapsAndDeduct()
    {
        int totalGaps = 0;
        

        // 遍历所有的拱弧进行缝隙扫描,代码彻底通用化！
        foreach (var arch in activeArches)
        {

            //如果没配圆心,或者这道弧线“拥有豁免权（不需要查缝隙）”,直接跳过！
            if (arch.center == null || !arch.requireGapScan) {
                Debug.Log(arch.archName + " 免疫缝隙扫描,跳过检测。");
                continue;
             }

            float angleStep = (arch.endAngle - arch.startAngle) / scanResolution;
            for (int i = 0; i <= scanResolution; i++)
            {
                float angle = (arch.startAngle + i * angleStep) * Mathf.Deg2Rad;
                Vector2 checkPoint = new Vector2(
                    arch.center.position.x + Mathf.Cos(angle) * arch.radius,
                    arch.center.position.y + Mathf.Sin(angle) * arch.radius
                );

                bool foundStone = false;
                Collider2D[] hits = Physics2D.OverlapCircleAll(checkPoint, arch.tolerance);
                foreach (var hit in hits)
                {
                    StoneProperty prop = hit.GetComponent<StoneProperty>();
                    if (prop != null && prop.stoneType == arch.targetStoneType) { foundStone = true; break; }
                }
                if (!foundStone) totalGaps++;
            }
        }

        if (totalGaps > 0)
        {
            DeductScore(totalGaps * penaltyPerGap);
            Debug.Log($"共检测到 {totalGaps} 处缝隙！");
        }
    }
    // --- 最终结算：扫描栏杆与望柱（全新纯数学区间法） ---
    public void ScanRailingsAndPillars(RailingCheckData config, List<GameObject> placedStones)
    {
        if (!config.enableCheck) return;

        Debug.Log("裁判开始执行栏板与望柱【数学区间】专项检测...");
        List<Transform> railings = new List<Transform>();
        List<Transform> pillars = new List<Transform>(); // 【新增】：把望柱也单独收录到一个名单里

        // 1. 分类挑出场上所有的“石栏板”和“望柱”
        foreach (var stone in placedStones)
        {
            if (stone == null) continue;
            StoneProperty prop = stone.GetComponent<StoneProperty>();
            if (prop != null)
            {
                if (prop.stoneType == config.railingType) railings.Add(stone.transform);
                else if (prop.stoneType == config.pillarType) pillars.Add(stone.transform);
            }
        }

        // 如果连栏板都没放,就不需要检测望柱了
        if (railings.Count < 2) return;

        // 2. 将栏板按 X 坐标从左到右排好队
        railings.Sort((a, b) => a.position.x.CompareTo(b.position.x));
        int missingPillars = 0;

        // 3. 检查相邻栏板中间有没有望柱
        for (int i = 0; i < railings.Count - 1; i++)
        {
            Vector2 leftRailing = railings[i].position;
            Vector2 rightRailing = railings[i + 1].position;

            // 如果两个栏板隔得太远（比如左桥头一个,右桥头一个）,说明中间本来就是断开的,不扣分
            if (Vector2.Distance(leftRailing, rightRailing) > config.maxRailingDistance) continue;

            bool foundPillar = false;

            // 【核心重构】：不再画圆！直接在望柱名单里,看有没有人的 X 坐标夹在这两个栏板中间
            foreach (var pillar in pillars)
            {
                // 加一点点容差（0.2f）,防止模型坐标边缘重叠导致漏判
                if (pillar.position.x >= leftRailing.x - 0.2f && pillar.position.x <= rightRailing.x + 0.2f)
                {
                    foundPillar = true;
                    break; // 找到了一个望柱,这道缝隙合格,跳出循环！
                }
            }

            // 如果找遍了所有的望柱,都没人站在这两个栏板中间,记录一次违规
            if (!foundPillar) missingPillars++;
        }

        // 4. 执行扣分
        if (missingPillars > 0)
        {
            int penalty = missingPillars * config.penaltyPerMissing;
            DeductScore(penalty);
            Debug.Log($"检测到 {missingPillars} 处【{config.railingType}】之间缺少【{config.pillarType}】！扣除 {penalty} 分。");
        }
        else
        {
            Debug.Log("【望柱检测完美通过！】所有相近的栏板之间均按规范摆放了望柱。");
        }
    }

    // 画线基础函数和扣分基础函数
    private void DeductScore(int amount) { currentScore = Mathf.Max(0, currentScore - amount); OnScoreChanged?.Invoke(currentScore); }
    public void RefundScore(int amount) { if (amount > 0) { currentScore = Mathf.Min(100, currentScore + amount); OnScoreChanged?.Invoke(currentScore); } }

    private void CreateArcLine(string name, Vector2 center, float radius, float start, float end)
    {
        GameObject lineObj = new GameObject(name);
        lineObj.transform.SetParent(this.transform);
        LineRenderer lr = lineObj.AddComponent<LineRenderer>();
        lr.material = lineMaterial; lr.startColor = lineColor; lr.endColor = lineColor;
        lr.startWidth = lineWidth; lr.endWidth = lineWidth; lr.useWorldSpace = true;

        int seg = 50; lr.positionCount = seg + 1;
        for (int i = 0; i <= seg; i++)
        {
            float ang = (start + i * (end - start) / seg) * Mathf.Deg2Rad;
            lr.SetPosition(i, new Vector3(center.x + Mathf.Cos(ang) * radius, center.y + Mathf.Sin(ang) * radius, 0));
        }
    }
}