using UnityEngine;
using System.Collections.Generic;

public class StoneSnapper : MonoBehaviour
{
    [Header("吸附设置")]
    public float snapThreshold = 0.5f;
    public LayerMask snapLayer;

    // 定义一个返回包,同时包含位置和旋转
    public struct SnapData
    {
        public Vector3 position;
        public Quaternion rotation;
        public bool isSnapped;
    }

    public SnapData GetSnapData(GameObject currentStone)
    {
        SnapData result = new SnapData();
        result.position = currentStone.transform.position;
        result.rotation = currentStone.transform.rotation;
        result.isSnapped = false;

        Transform[] myPoints = GetSnapPoints(currentStone);
        Collider2D[] nearbyPoints = Physics2D.OverlapCircleAll(currentStone.transform.position, 2.0f, snapLayer);

        float minDistance = float.MaxValue;

        foreach (var otherCollider in nearbyPoints)
        {
            if (otherCollider.transform.IsChildOf(currentStone.transform)) continue;

            foreach (var myPoint in myPoints)
            {
                float dist = Vector2.Distance(myPoint.position, otherCollider.transform.position);

                if (dist < snapThreshold && dist < minDistance)
                {
                    minDistance = dist;

                    // 1. 位置吸附逻辑 (Offset 算法)
                    Vector3 offset = otherCollider.transform.position - myPoint.position;
                    result.position = currentStone.transform.position + offset;

                    // 2. 角度吸附逻辑
                    // 我们直接让石头的旋转等于“插座”的旋转
                    result.rotation = otherCollider.transform.rotation;

                    result.isSnapped = true;
                }
            }
        }
        return result;
    }

    private Transform[] GetSnapPoints(GameObject obj)
    {
        List<Transform> points = new List<Transform>();
        foreach (Transform child in obj.transform)
        {
            if (child.CompareTag("SnapPoint")) points.Add(child);
        }
        return points.ToArray();
    }
}