using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class DialogueManager : MonoBehaviour
{
    public static DialogueManager Instance { get; private set; }
    
    public TextMeshProUGUI dialogueText;
    public TextMeshProUGUI speakerName;
    public Image portrait;
    
    public DialogueSequence dialogueSequence;

    public GameObject dialogueCanvas;

    public float charInterval = 0.1f;
    
    private bool isKeyPressed = false;
    private bool isLineFinished = false;

    void Awake()
    {
        Instance = this;
        dialogueCanvas.SetActive(false);
    }
    
    void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            isKeyPressed = true;
        }
    }

    public void StartDialogue()
    {
        StartDialogue(dialogueSequence);
    }
    public void StartDialogue(DialogueSequence dialogueSequence)
    {
        dialogueCanvas.SetActive(true);
        StartCoroutine(DisplayDialogue(dialogueSequence));
    }

    private void EndDialogue()
    {
        dialogueCanvas.SetActive(false);
    }

    public System.Collections.IEnumerator DisplayDialogue(DialogueSequence dialogueSequence)
    {
        foreach (DialogueLine line in dialogueSequence.lines)
        {
            StartCoroutine(DisplayLine(line));
            while (!isKeyPressed||!isLineFinished)
            {
                yield return null;
            }
            isLineFinished = false;
            isKeyPressed = false;
        }
        EndDialogue();
    }

    private System.Collections.IEnumerator DisplayLine(DialogueLine line)
    {
        int index = 0;
        dialogueText.text = line.text;
        speakerName.text = line.speakerName;
        portrait.sprite = line.portrait;

        dialogueText.maxVisibleCharacters = 0;
        while (index <= dialogueText.text.Length)
        {
            if (isKeyPressed)
            {
                isLineFinished = true;
                isKeyPressed = false;
                dialogueText.maxVisibleCharacters = dialogueText.text.Length;
                yield break;
            }
            dialogueText.maxVisibleCharacters = index;
            index++;
            yield return new WaitForSeconds(charInterval);
        }
        isLineFinished = true;
    }
}
