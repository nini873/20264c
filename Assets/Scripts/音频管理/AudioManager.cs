using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance;

    [Header("播放通道 (CD机)")]
    public AudioSource bgmSource; // 播背景音乐的通道
    public AudioSource sfxSource; // 播短促音效的通道

    [Header("背景音乐 (本关卡专属)")]
    public AudioClip currentLevelBGM;      // 7 或 8. 教学关/第二关 BGM

    [Header("UI 交互音效 (分配给按钮)")]
    public AudioClip clickSound;           // 1. 点击音效(书页翻动)
    public AudioClip popupSound;           // 6. 弹窗提示音(点头像、点提示)
    public AudioClip materialSelectSound;  // 9. 材料选择音效(点材料栏)

    [Header("游戏进程音效 (代码自动调用)")]
    public AudioClip sceneLoadSound;       // 3. 关卡载入(长书页)
    public AudioClip successPromptSound;   // 4. 成功提示音
    public AudioClip failPromptSound;      // 5. 失败提示音
    public AudioClip levelClearSound;      // 2. 通关音效

    void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        // 1. 场景一加载,立刻播放关卡载入音效
        PlaySFX(sceneLoadSound);

        // 2. 自动播放本关卡的 BGM,并设置循环
        if (currentLevelBGM != null && bgmSource != null)
        {
            bgmSource.clip = currentLevelBGM;
            bgmSource.loop = true;
            bgmSource.Play();
        }
    }

    // 万能播放音效方法（供代码调用）
    public void PlaySFX(AudioClip clip)
    {
        if (clip != null && sfxSource != null)
        {
            // 使用 PlayOneShot 允许音效叠加,不会打断上一个音效
            sfxSource.PlayOneShot(clip);
        }
    }

    // ==========================================
    // 下面这些方法,专门留给你在 Unity 面板里给 Button 绑定的！
    // ==========================================
    public void PlayClickSFX() { PlaySFX(clickSound); }
    public void PlayPopupSFX() { PlaySFX(popupSound); }
    public void PlayMaterialSelectSFX() { PlaySFX(materialSelectSound); }
}