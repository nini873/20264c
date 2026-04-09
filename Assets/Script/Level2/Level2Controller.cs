using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using System.Linq;

/// <summary>
/// 赵州桥复原项目 - 第二关核心逻辑控制器
/// 架构准则：表现层解耦 (Logic ⊥ View)、数据驱动、状态机管理。
/// 修复点：移除了导致卡顿的协程输入缓冲，修复了关卡进度重置 Bug，增加了输入锁定保护。
/// </summary>
[AddComponentMenu("Zhaozhou/Level2 Controller")]
public class Level2Controller : MonoBehaviour
{
    // 定义受力阶段的有限状态机
    public enum GameState
    {
        Init,       // 初始化
        Hinting,    // 记忆阶段：展示受力图
        Inputting,  // 输入阶段：玩家录入箭头序列
        Locked,     // 锁定阶段：输入错误后的惩罚性停顿，防止连击
        Placing,    // 放置阶段：序列正确后，等待按方向键放置
        Completed   // 关卡全完成
    }

    [Header("1. 核心配置数据 (Data-Driven)")]
    [Tooltip("通过 ScriptableObject 配置的桥块数据列表")]
    public List<BridgePartData> allBridgeParts;

    [Header("2. 计时器参数")]
    public float maxHintTime = 6.0f;    // 记忆大图停留时间
    public float errorLockTime = 2.0f;  // 错误提示停留时间

    private float stateTimer;           // 通用状态倒计时器
    private int currentPartIndex = 0;   // 当前处理的桥块索引（0-7）
    private bool hasUsedTab = false;    // 每个构件的重看机会标识

    [Header("3. 内部运行状态")]
    private GameState currentState = GameState.Init;
    private List<ForceDir> playerSequence = new List<ForceDir>(); // 玩家实时输入的受力序列

    [Header("4. 外部组件依赖")]
    public InputHandler inputHandler;   // 必须在面板拖入负责按键解析的脚本

    // ================= 5. 协议：事件驱动 (Action / UnityEvent) =================
    [Header("5. 表现层事件 (与 UI/动画 解耦)")]
    public UnityEvent<Sprite> OnHintStarted;  // 通知 View 展示图片
    public UnityEvent OnHintEnded;            // 通知 View 隐藏图片
    public UnityEvent<string> OnGameMessage;  // 广播反馈文字（TMP）
    public UnityEvent<ForceDir> OnForceAdded; // 玩家每按对一个有效键，广播一次（用于生成 UI 箭头）
    public UnityEvent OnSequenceCleared;      // 判定失败或换关时，清理 UI 箭头
    public UnityEvent OnPartCompleted;        // 单个构件拼装成功事件（音效/特效）

    private void Start()
    {
        // 安全检查
        if (allBridgeParts == null || allBridgeParts.Count == 0)
        {
            Debug.LogError("[Logic] 严重错误：未在 Inspector 分配桥块数据！");
            return;
        }

        // 读取存档：从 PlayerPrefs 恢复进度
        currentPartIndex = PlayerPrefs.GetInt("Lvl2Progress", 0);

        // 防御式编程：防止索引越界
        if (currentPartIndex >= allBridgeParts.Count)
        {
            currentPartIndex = 0;
            PlayerPrefs.SetInt("Lvl2Progress", 0);
        }

        SwitchState(GameState.Hinting);
    }

    private void Update()
    {
        // 更新通用计时器
        if (stateTimer > 0) stateTimer -= Time.deltaTime;

        // 状态机主逻辑循环
        switch (currentState)
        {
            case GameState.Hinting:
                // 记忆倒计时结束，自动进入输入模式
                if (stateTimer <= 0) SwitchState(GameState.Inputting);
                break;

            case GameState.Inputting:
                HandleInputtingLogic();
                break;

            case GameState.Locked:
                // 错误提示时间到，重回记忆阶段
                if (stateTimer <= 0) SwitchState(GameState.Hinting);
                break;

            case GameState.Placing:
                HandlePlacingLogic();
                break;
        }
    }

    [Header("输入缓冲配置")]
    public float directionBufferTime = 0.05f; // 50毫秒缓冲，足够人类按准组合键
    private float currentBufferTimer = 0f;
    private bool isBuffering = false;
    /// <summary>
    /// 处理输入阶段的按键监听
    /// </summary>
    private void HandleInputtingLogic()
    {
        // 1. 重看功能 (Tab)
        if (Input.GetKeyDown(KeyCode.Tab) && !hasUsedTab)
        {
            hasUsedTab = true;
            SwitchState(GameState.Hinting);
            return;
        }

        // 2. 判定功能 (Space)
        if (Input.GetKeyDown(KeyCode.Space))
        {
            VerifySequence();
            return;
        }

        // 2. 改进的录入逻辑
        // 只要检测到有任何方向键按下，开启一个极短的“收集窗口”
        if (IsAnyDirectionPressed() && !isBuffering)
        {
            isBuffering = true;
            currentBufferTimer = directionBufferTime;
        }

        if (isBuffering)
        {
            currentBufferTimer -= Time.deltaTime;

            // 当收集窗口结束时，读取此时此刻所有按键的“最终合力”
            if (currentBufferTimer <= 0)
            {
                ForceDir finalDir = inputHandler.GetCurrentForceInput();
                if (finalDir != ForceDir.None)
                {
                    playerSequence.Add(finalDir);
                    // --- 核心修改：通过加入步数前缀，强制让控制台不折叠日志 ---
                    int count = playerSequence.Count;
                    string timestamp = System.DateTime.Now.ToString("HH:mm:ss.ff"); // 精确到毫秒的时间戳

                    // 打印格式：[第N步][时间] 方向 -> 当前全序列
                    Debug.Log($"<b><color=#00FF00>[第 {count} 步]</color></b> <color=grey>[{timestamp}]</color> " +
                              $"录入: <color=white><b>{finalDir}</b></color> " +
                              $"| 序列: <color=#7F7F7F>{string.Join(" -> ", playerSequence)}</color>");
                    OnForceAdded.Invoke(finalDir);
                }
                isBuffering = false;
            }
        }
    }

    /// <summary>
    /// 执行序列比对判定
    /// </summary>
    private void VerifySequence()
    {
        var correctSeq = allBridgeParts[currentPartIndex].correctForceSequence;

        // 详细判定日志
        Debug.Log("<color=#00FFFF>--- 判定报告 ---</color>");
        Debug.Log($"目标: {string.Join(", ", correctSeq)}");
        Debug.Log($"玩家: {string.Join(", ", playerSequence)}");

        if (playerSequence.SequenceEqual(correctSeq))
        {
            // 比对成功
            currentState = GameState.Placing;
            OnGameMessage.Invoke("<color=green>「受力正确！」</color>请按下朝向键进行放置。");
        }
        else
        {
            // 比对失败：执行锁定惩罚逻辑
            OnGameMessage.Invoke("<color=red>「受力顺序错误，再想一想吧！」</color>");

            // 立即清理数据和 UI 表现
            playerSequence.Clear();
            OnSequenceCleared.Invoke();

            // 切换到锁定状态，防止玩家立刻按键
            stateTimer = errorLockTime;
            currentState = GameState.Locked;
        }
    }
    int wrongPlacementCount = 0;
    /// <summary>
    /// 处理最终放置（Placing）阶段的朝向检测
    /// </summary>
    private void HandlePlacingLogic()
    {
        // 限制：必须是纯方向键（不带 Ctrl）
        if (Input.anyKeyDown && !Input.GetKey(KeyCode.LeftControl))
        {
            // 1. 检查是否按下了该构件预设的正确放置键
            if (Input.GetKeyDown(allBridgeParts[currentPartIndex].finalPlacementKey))
            {
                wrongPlacementCount = 0; // 成功后重置错误计数
                FinalizeCurrentPart();
            }
            // 2. 如果按下了其他方向键
            else if (IsAnyDirectionPressed())
            {
                wrongPlacementCount++;
                string timestamp = System.DateTime.Now.ToString("HH:mm:ss.ff");

                // --- 核心修改：通过加入错误计数和时间戳，强制破除折叠 ---
                Debug.Log($"<color=#FFA500>[放置尝试 #{wrongPlacementCount}]</color> <color=grey>[{timestamp}]</color> " +
                          $"检测到按键，但与预设朝向 <b>{allBridgeParts[currentPartIndex].finalPlacementKey}</b> 不符。");

                OnGameMessage.Invoke($"「朝向不对，再看一眼受力图吧！(第{wrongPlacementCount}次错)」");
            }
        }
    }

    /// <summary>
    /// 完成当前构件，推进进度
    /// </summary>
    private void FinalizeCurrentPart()
    {
        OnPartCompleted.Invoke(); // 触发成功音效或粒子特效
        OnGameMessage.Invoke("「构件放置成功！」");

        // 进度保存
        currentPartIndex++;
        PlayerPrefs.SetInt("Lvl2Progress", currentPartIndex);

        // 检查是否全部通关
        if (currentPartIndex >= allBridgeParts.Count)
        {
            currentState = GameState.Completed;
            OnGameMessage.Invoke("<color=yellow>赵州桥复原完成！你成功掌握了石拱桥受力奥秘。</color>");
        }
        else
        {
            // 准备进入下一个构件循环
            wrongPlacementCount = 0; // 重置错误计数
            playerSequence.Clear();
            OnSequenceCleared.Invoke();
            hasUsedTab = false;
            // 核心修复：此处切不可将 currentPartIndex 重置为 0
            SwitchState(GameState.Hinting);
        }
    }

    /// <summary>
    /// 状态切换中心（Entry Logic）
    /// </summary>
    private void SwitchState(GameState newState)
    {
        currentState = newState;
        switch (newState)
        {
            case GameState.Hinting:
                stateTimer = maxHintTime;
                OnHintStarted.Invoke(allBridgeParts[currentPartIndex].forceDiagram);
                OnGameMessage.Invoke("请观察并记忆当前构件的受力方向...");
                break;

            case GameState.Inputting:
                OnHintEnded.Invoke();
                OnGameMessage.Invoke("请按顺序输入受力序列（Ctrl组合斜向）...");
                break;
        }
    }

    private bool IsAnyDirectionPressed()
    {
        return Input.GetKeyDown(KeyCode.UpArrow) || Input.GetKeyDown(KeyCode.DownArrow) ||
               Input.GetKeyDown(KeyCode.LeftArrow) || Input.GetKeyDown(KeyCode.RightArrow);
    }
}