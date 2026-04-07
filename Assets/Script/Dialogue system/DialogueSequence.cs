using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class DialogueLine {
    public string speakerName;
    [TextArea]
    public string text;
    public Sprite portrait;
}

[CreateAssetMenu(menuName = "Dialogue/DialogueSequence")]
public class DialogueSequence : ScriptableObject {
    public List<DialogueLine> lines;
}
