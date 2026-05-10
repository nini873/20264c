using UnityEngine;
using UnityEngine.UI;

public class Changes : MonoBehaviour
{
    [Header("配置两张要切换的精灵")]
    public Sprite sprite1;
    public Sprite sprite2;

    private Image _img;
    private bool isFirst = true;

    void Awake()
    {
        // 获取自身Image组件
        _img = GetComponent<Image>();
        // 默认显示第一张
        _img.sprite = sprite1;
    }

    // 给Image添加点击事件调用这个方法
    public void OnClickSwitch()
    {
        isFirst = !isFirst;
        _img.sprite = isFirst ? sprite1 : sprite2;
    }
}