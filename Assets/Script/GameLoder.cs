using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

public class GameLoader : MonoBehaviour
{
    public static GameLoader Instance; // 单例，方便全场调用
    private string currentLevelName = "";
    public GameObject startMenu;//主场景的UI

    [Header("数据中心")]
    public int totalScore = 0; // 你的金库：全局总分
    public TMPro.TextMeshProUGUI scoreText; // 你的告示牌：拖入 Main 场景的 Text(TMP)

    [Header("转场设置")]
    public CanvasGroup faderGroup; // 把刚才的 Fader 物体挂上 CanvasGroup 组件并拖进来
    public float fadeSpeed = 1.5f; // 渐变速度
    void Awake()
    {
        // 确保只有一个管理器，且切换时不销毁
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
        SceneManager.LoadSceneAsync("Dialogue UI", LoadSceneMode.Additive);
    }

    // 核心方法：加载新关卡
    public void SwitchLevel(string nextLevelName)
    {
        Debug.Log($"准备前往：{nextLevelName}，当前记录为：{currentLevelName}");
        //开启协程
        StartCoroutine(UpdateLevelRoutine(nextLevelName));
    }
    //这里使用协程更新关卡
    IEnumerator UpdateLevelRoutine(string nextLevelName)
    {
        //0.先挂起幕布,加载过场动画
        faderGroup.blocksRaycasts = true;//设计为屏幕不可交互
        yield return StartCoroutine(Fade(1));
        // 1. 如果当前有旧关卡，先卸载
        if (!string.IsNullOrEmpty(currentLevelName))
        {
            yield return SceneManager.UnloadSceneAsync(currentLevelName);//这是卸载叠加的场景
            Debug.Log($"已卸载：{currentLevelName}");
        }
        if (nextLevelName == "Main")
        {
            startMenu.SetActive(true);
            // 这里不需要 LoadScene，因为 Main 一直在内存里没走
            Debug.Log("已回到主场景底座");
            //这里要把Main重新归为活跃场景 
            
            SceneManager.SetActiveScene(SceneManager.GetSceneByName(nextLevelName));
            //并且把当前场景更换为Main 否则当前场景还在最后一个场景 会出BUG
            currentLevelName = nextLevelName;

            yield return StartCoroutine(Fade(0));
            faderGroup.blocksRaycasts = false;
            yield break; // 提前结束协程，不再往下执行加载逻辑
        }
        // 2. 异步叠加加载新关卡
        AsyncOperation op = SceneManager.LoadSceneAsync(nextLevelName, LoadSceneMode.Additive);
        //additive是使用了叠加模式,可以同时叠加场景
        //不用反复关某个场景 

        while (!op.isDone)
        {
            Debug.Log($"加载进度: {op.progress * 100}%");
            yield return null;
        }
        //默认关掉主UI
        startMenu.SetActive(false);

        // 3. 设置新场景为“活跃场景”，这样灯光和物理才会生效
        Scene nextScene = SceneManager.GetSceneByName(nextLevelName);
        // 遍历新场景里所有的根节点物体（也就是最外层的物体）
        // 这样做可以确保无论你在编辑器里是否关掉了它们，现在都由主程序统一开启
        foreach (GameObject rootObj in nextScene.GetRootGameObjects())
        {
            rootObj.SetActive(true);
        }

       
        //同时物体的生成默认是进活跃场景而不是旧场景
        SceneManager.SetActiveScene(nextScene);

        currentLevelName = nextLevelName;
        Debug.Log($"已进入新关卡：{currentLevelName}");

        //最后拉开幕布
        yield return StartCoroutine(Fade(0));
        faderGroup.blocksRaycasts = false;//设置为屏幕可交互
    }
    // 报账接口：给别人调用的方法
    public void AddScore(int amount)
    {
        totalScore += amount;
        Debug.Log($"得分！当前总计: {totalScore}");

        // 实时更新 UI
        if (scoreText != null)
        {
            scoreText.text = $"科普积分: {totalScore}";
        }
    }

    // 渐变核心协程
    IEnumerator Fade(float targetAlpha)
    {
        while (!Mathf.Approximately(faderGroup.alpha, targetAlpha))
        {
            // 每一帧挪一点点
            faderGroup.alpha = Mathf.MoveTowards(faderGroup.alpha, targetAlpha, fadeSpeed * Time.deltaTime);
            //这里的变化都要乘以增量时间
            yield return null;
        }
    }
}