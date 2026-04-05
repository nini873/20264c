using UnityEngine;

public class QuizButton : MonoBehaviour
{
    // 在 Inspector 面板里设置分值，比如填 10
    public int scoreValue = 10;

    // 这个方法绑定到 Button 的 OnClick 事件
    public void SendScore()
    {
        // 跨场景呼叫：老大，我这儿加分！
        if (GameLoader.Instance != null)
        {
            GameLoader.Instance.AddScore(scoreValue);
        }
        else
        {
            Debug.LogError("找不到 GameLoader！请检查是否从 Main 场景启动。");
        }
    }
}