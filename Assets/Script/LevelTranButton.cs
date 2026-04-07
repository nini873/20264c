using UnityEngine;
using UnityEngine.UI;

public class LevelTransitionButton : MonoBehaviour
{
    public string targetSceneName; // 在 Inspector 里填入 "Level_Quiz"

    void Start()
    {
        // 1. 获取当前物体上的 Button 组件
        Button btn = GetComponent<Button>();

        // 2. 通过代码绑定点击事件，而不是用鼠标拖
        btn.onClick.AddListener(OnButtonClick);
    }

    void OnButtonClick()
    {
        // 3. 直接调用我们之前写的全局单例
        if (GameLoader.Instance != null)
        {
            GameLoader.Instance.SwitchLevel(targetSceneName);
        }
        else
        {
            Debug.LogError("找不到 GameLoader 实例！请确保从 Main 场景启动游戏。");
        }
        DialogueManager.Instance.StartDialogue();
    }
}