using UnityEngine;
using UnityEngine.EventSystems;

[RequireComponent(typeof(HistoryManager))]
[RequireComponent(typeof(ScoreManager))] // 【新增】强制绑定裁判组件
public class StoneBuilder : MonoBehaviour
{
    [Header("建造设置")]
    public float rotationSpeed = 150f;

    private GameObject currentStone;

    // 【更改3】：用于存储当前被鼠标选中的石块
    public GameObject selectedStone { get; private set; }
    private Color originalColor;

    private HistoryManager historyManager;
    private StoneSnapper snapper;
    private ScoreManager scoreManager; // 【新增】裁判引用

    void Start()
    {
        historyManager = GetComponent<HistoryManager>();
        snapper = GetComponent<StoneSnapper>();
        scoreManager = GetComponent<ScoreManager>(); // 【新增】获取裁判
    }

    void Update()
    {
        if (currentStone != null)
        {
            FollowMouse();
            HandleRotation();
            HandlePlacement();
        }
        else
        {
            // 如果手里没石头,允许玩家在画布上点选已有石头
            HandleSelection();
        }
    }

    public void SpawnStoneForDragging(GameObject stonePrefab)
    {
        CancelCurrentDragging();
        DeselectStone(); // 生成新石头时,取消之前的选中状态
        currentStone = Instantiate(stonePrefab, GetMouseWorldPosition(), Quaternion.identity);
    }

    public void CancelCurrentDragging()
    {
        if (currentStone != null)
        {
            Destroy(currentStone);
            currentStone = null;
        }
    }

    public bool IsDragging() => currentStone != null;

    private void FollowMouse()
    {
        currentStone.transform.position = GetMouseWorldPosition();

        if (snapper != null)
        {
            var snapData = snapper.GetSnapData(currentStone);
            if (snapData.isSnapped)
            {
                currentStone.transform.position = snapData.position;
            }
        }
    }

    private void HandleRotation()
    {
        if (Input.GetKey(KeyCode.A)) currentStone.transform.Rotate(Vector3.forward, rotationSpeed * Time.deltaTime);
        else if (Input.GetKey(KeyCode.D)) currentStone.transform.Rotate(Vector3.forward, -rotationSpeed * Time.deltaTime);
    }

    private void HandlePlacement()
    {
        if (Input.GetMouseButtonDown(0))
        {
            if (EventSystem.current.IsPointerOverGameObject()) return;
            historyManager.RecordStone(currentStone);
            // 【新增】：放好石头后,让裁判检查是否超出对应的拱形范围
            if (scoreManager != null)
            {
                scoreManager.EvaluatePlacement(currentStone);
            }
            currentStone = null;
        }
    }

    // 【更改4】：核心的点选逻辑
    private void HandleSelection()
    {
        if (Input.GetMouseButtonDown(0))
        {
            // 防止点穿 UI 按钮
            if (EventSystem.current.IsPointerOverGameObject()) return;

            // 获取鼠标位置,并检测该点是否与任何 Collider2D 重叠
            Collider2D hit = Physics2D.OverlapPoint(GetMouseWorldPosition());

            if (hit != null)
            {
                // 如果点到了石块（确认它带有 StoneProperty 标签）
                StoneProperty prop = hit.GetComponent<StoneProperty>();
                if (prop != null)
                {
                    SelectStone(prop.gameObject);
                }
            }
            else
            {
                // 点到了空白处,取消选中
                DeselectStone();
            }
        }
    }

    private void SelectStone(GameObject stone)
    {
        DeselectStone(); // 选新石头前,先重置上一个
        selectedStone = stone;

        // 更改颜色为黄色高亮
        SpriteRenderer sr = selectedStone.GetComponent<SpriteRenderer>();
        if (sr != null)
        {
            originalColor = sr.color;
            sr.color = Color.yellow;
        }
    }

    public void DeselectStone()
    {
        if (selectedStone != null)
        {
            // 恢复原来的颜色
            SpriteRenderer sr = selectedStone.GetComponent<SpriteRenderer>();
            if (sr != null) sr.color = originalColor;

            selectedStone = null;
        }
    }

    private Vector3 GetMouseWorldPosition()
    {
        Vector3 mousePos = Input.mousePosition;
        mousePos.z = -Camera.main.transform.position.z;
        return Camera.main.ScreenToWorldPoint(mousePos);
    }
}