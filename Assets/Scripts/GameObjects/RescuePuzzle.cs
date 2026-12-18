using UnityEngine;

public class RescuePuzzle : MonoBehaviour
{
    [Header("Quest References")]
    [SerializeField] private RiddleGhost riddleGhost;

    [Header("Audio")]
    [SerializeField] private AudioSource completionSound;

    [Header("Camera Focus")]
    [SerializeField] private CatSwitcher catSwitcher;
    [SerializeField] private Transform gateCameraFocus;
    [SerializeField] private float cameraPanDuration = 2f;

    [Header("Puzzle Progress")]
    [SerializeField] private bool object1Placed;
    [SerializeField] private bool object2Placed;
    [SerializeField] private bool object3Placed;
    [SerializeField] private bool puzzleComplete;

    public void PlaceObject1()
    {
        object1Placed = true;
        CheckPuzzle();
    }

    public void PlaceObject2()
    {
        object2Placed = true;
        CheckPuzzle();
    }

    public void PlaceObject3()
    {
        object3Placed = true;
        CheckPuzzle();
    }

    private void CheckPuzzle()
    {
        if (puzzleComplete)
            return;

        if (object1Placed && object2Placed && object3Placed)
        {
            puzzleComplete = true;

            riddleGhost.CompleteQuest();

            if (completionSound != null)
                completionSound.Play();

            if (catSwitcher != null && gateCameraFocus != null)
            {
                catSwitcher.PanToTarget(
                    gateCameraFocus,
                    cameraPanDuration
                );
            }

            Debug.Log("Rescue puzzle completed!");
        }
    }
}
