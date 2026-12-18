using UnityEngine;
using TMPro;

public class CutsceneNarration : MonoBehaviour
{
    [SerializeField] private TMP_Text narrationText;

    [TextArea(2, 5)]
    [SerializeField] private string[] narrationLines;

    public void ShowNarration(int frameNumber)
    {
        if (frameNumber >= 1 && frameNumber <= narrationLines.Length)
        {
            narrationText.text = narrationLines[frameNumber - 1];
        }
    }

    public void ClearNarration()
    {
        narrationText.text = "";
    }
}
