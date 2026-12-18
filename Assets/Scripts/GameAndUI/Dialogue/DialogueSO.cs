
using UnityEngine;

[CreateAssetMenu(fileName = "DialogueSO", menuName = "Dialogue/DialogueNode")]
public class DialogueSO : ScriptableObject
{
    public DialogueLine[] lines;
}

public enum TutorialAction
{
    None,
    Move,
    Jump,
    Interact,
    Attack,
    SwitchCat,
    Pause

}

[System.Serializable]
public class DialogueLine
{
    [TextArea(3, 5)]
    public string text;

    public TutorialAction requiredAction;
    public bool panCameraToPortal;
    public bool panCameraToGhost;
}
