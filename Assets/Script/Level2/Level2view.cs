using UnityEngine;
using UnityEngine.UI;
using TMPro;
/// <summary>
/// 第二关视觉表现层（皮肉）
/// 职责：管理所有 UI 组件的显隐、文本更新及动效，不包含任何逻辑判断。
/// </summary>
public class Level2View : MonoBehaviour
{
    [Header("UI 组件绑定")]
    [Tooltip("受力图提示面板")]
    public GameObject hintPanel;
    [Tooltip("受力图展示图片")]
    public Image hintImage;
    [Tooltip("当前状态反馈提示文字")]
    public TMP_Text statusText;
    
    // ================= 公开接口 (供 Logic 层调用) =================

    /// <summary>
    /// 显示受力图记忆面板
    /// </summary>
    /// <param name="diagram">从数据层传来的对应构件示意图</param>
    public void ShowHintImage(Sprite diagram)
    {
        // 安全性检查：防止未分配图片导致报错
        if (diagram == null)
        {
            Debug.LogWarning("[View] 未找到对应的受力示意图，请检查数据配置。");
            return;
        }

        hintPanel.SetActive(true);
        hintImage.sprite = diagram;
        //UpdateStatusText("请观察并记忆当前构件的受力方向...");
    }

    /// <summary>
    /// 隐藏记忆面板，提示开始输入
    /// </summary>
    public void HideHintImage()
    {
        //UpdateStatusText("请按顺序输入受力序列（八向）...");
        hintPanel.SetActive(false);
       
    }

    /// <summary>
    /// 处理当前录入的UI显示
    /// </summary>
    public void InputUI()
    {
        
        //Debug.Log("当前的受力箭头已经在面板上加入");

    }
    /// <summary>
    /// 更新屏幕中心的提示文字
    /// </summary>
    /// <param name="message">来自 Logic 层的反馈消息</param>
    public void UpdateStatusText(string message)
    {
        if (statusText != null)
        {
            statusText.text = message;
            Debug.Log($"当前正在播报{message}");
        }
    }
   
    /// <summary>
    /// 成功反馈（预留接口）
    /// 程序员 A 可以在这里挂载粒子特效或屏幕震动脚本
    /// </summary>
    public void PlayPlacementEffect()
    {
        // 此处可扩展：GameObject.Instantiate(successParticle);
        Debug.Log("[View] 播放构件砌入动画与音效");
    }

    /// <summary>
    /// 清空 UI 上显示的受力箭头图标
    /// 确保表现层与逻辑层 playerSequence.Clear() 同步
    /// </summary>
    public void ClearArrowIcons()
    {
        Debug.Log("[View] 已清空 UI 箭头序列显示");
    }
}