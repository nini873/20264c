using UnityEngine;
using UnityEngine.SceneManagement;

public class GameBtnFunc : MonoBehaviour
{
    
    // 按钮功能类型
    public enum BtnFunction
    {
        NextLevel,  // 下一关
        QuitGame    // 关闭游戏
    }

    public BtnFunction nowBtnFunc;

    // 按钮点击事件调用这个方法
    public void OnClickBtn()
    {
        switch (nowBtnFunc)
        {
            case BtnFunction.NextLevel:
                LoadNextLevel();
                break;
            case BtnFunction.QuitGame:
                CloseGame();
                break;
            default: break;
        }
    }

    // 切换下一关
    void LoadNextLevel()
    {
        // 获取当前场景索引 +1
        int nextSceneIndex = SceneManager.GetActiveScene().buildIndex + 1;

        // 判断是否还有下一关
        if (nextSceneIndex < SceneManager.sceneCountInBuildSettings)
        {
            SceneManager.LoadScene(nextSceneIndex);
        }
        else
        {
            Debug.Log("已经是最后一关，没有下一关了！");
        }
    }

    // 关闭游戏
    void CloseGame()
    {
#if UNITY_EDITOR
        // 编辑器模式下停止运行
        UnityEditor.EditorApplication.isPlaying = false;
#else
        // 打包后退出程序
        Application.Quit();
#endif
    }
}