using UnityEngine;

// 定义枚举：8个受力方向
//N 上 S 下 E 右 W左
public enum ForceDir { None, N, S, E, W, NE, NW, SE, SW }



public class InputHandler : MonoBehaviour
{
    public ForceDir GetCurrentForceInput()
    {
        // 使用 GetKey 检查这一刻状态
        bool isCtrl = Input.GetKey(KeyCode.LeftControl) || Input.GetKey(KeyCode.RightControl);
        bool up = Input.GetKey(KeyCode.UpArrow);
        bool down = Input.GetKey(KeyCode.DownArrow);
        bool left = Input.GetKey(KeyCode.LeftArrow);
        bool right = Input.GetKey(KeyCode.RightArrow);

        if (isCtrl)
        {
            if (up && right) return ForceDir.NE;
            if (up && left) return ForceDir.NW;
            if (down && right) return ForceDir.SE;
            if (down && left) return ForceDir.SW;
        }

        if (up) return ForceDir.N;
        if (down) return ForceDir.S;
        if (left) return ForceDir.W;
        if (right) return ForceDir.E;

        return ForceDir.None;
    }
}