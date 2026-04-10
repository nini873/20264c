using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.SceneManagement;

public class DialogueManager : MonoBehaviour
{
    //对话UI组件
    public GameObject dialogueCanvas;
    public TextMeshProUGUI dialogueText;
    public TextMeshProUGUI speakerName;
    public Image portrait;
    
    //键和对应的对话序列
    public List<string> dialogueKeys;
    public List<DialogueSequence> dialogueSequences;
    
    //打字机效果每个字之间的间隔时间
    public float charInterval = 0.1f;
    
    //DialogueManager实例
    public static DialogueManager Instance { get; private set; }
    
    //初始化对话系统
    public static void DialogueSysInit()
    {
        if (Instance == null)
        {
            SceneManager.LoadSceneAsync("Dialogue UI", LoadSceneMode.Additive);
        }
        else
        {
            Debug.LogError("重复初始化对话系统，请检查你的脚本");
        }
    }
    
    //开始播放对应键的对话
    public void StartDialogue(string key)
    {
        if (!isDialogueActive)
        {
            isDialogueActive = true;
            if (dialogues.ContainsKey(key))
            {
                dialogueCanvas.SetActive(true);
                StartCoroutine(DisplayDialogue(dialogues[key]));
            }
            else
            {
                Debug.LogError("无法找到键为 " + key + " 的对话");
                isDialogueActive = false;
            }
        }
        else
        {
            Debug.LogError("重复播放对话，请检查你的脚本");
        }
    }
    //下面不用看
    
    //对话系统状态机
    private enum DialogueState
    {
        Typewriting,
        LineFinished,
        NextLine
    }
    private DialogueState dialogueState = DialogueState.LineFinished;
    
    //储存键值对的字典
    private Dictionary<string,DialogueSequence> dialogues;
    
    //防呆
    private bool isDialogueActive = false;

    void Awake()
    {
        Instance = this;
    }
    
    void Start()
    {
        //把List组装成字典
        dialogues = new Dictionary<string, DialogueSequence>();
        for (int i = 0; i < Math.Min(dialogueKeys.Count,dialogueSequences.Count); i++)
        {
            dialogues[dialogueKeys[i]] = dialogueSequences[i];
        }
        dialogueCanvas.SetActive(false);
    }
    
    void Update()
    {
        if (Input.anyKeyDown)
        {
            //转换到下个状态
            dialogueState = dialogueState switch
            {
                DialogueState.Typewriting => DialogueState.LineFinished,
                DialogueState.LineFinished => DialogueState.NextLine,
                _ => dialogueState
            };
        }
    }

    void OnDestroy()
    {
        Instance = null;
    }
    
    private void EndDialogue()
    {
        //关闭界面
        dialogueCanvas.SetActive(false);
        isDialogueActive = false;
    }

    private System.Collections.IEnumerator DisplayDialogue(DialogueSequence dialogueSequence)
    {
        foreach (DialogueLine line in dialogueSequence.lines)
        {
            dialogueState = DialogueState.Typewriting;
            yield return DisplayLine(line);
            while (dialogueState != DialogueState.NextLine)
            {
                yield return null;
            }
        }
        EndDialogue();
    }

    private System.Collections.IEnumerator DisplayLine(DialogueLine line)
    {
        int index = 0;
        dialogueText.text = line.text;
        speakerName.text = line.speakerName;
        portrait.sprite = line.portrait;

        dialogueText.maxVisibleCharacters = index;
        while (index < dialogueText.text.Length)
        {
            index++;
            if (dialogueState == DialogueState.LineFinished)
            {
                dialogueText.maxVisibleCharacters = dialogueText.text.Length;
                yield break;
            }
            dialogueText.maxVisibleCharacters = index;
            yield return new WaitForSeconds(charInterval);
        }
        dialogueState = DialogueState.LineFinished;
    }
}
