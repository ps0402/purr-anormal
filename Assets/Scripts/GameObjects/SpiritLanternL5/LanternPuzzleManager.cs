using UnityEngine;

public class LanternPuzzleManager : MonoBehaviour
{
    [Header("Puzzle References")]
    [SerializeField] private SpiritLantern[] lanterns;
    [SerializeField] private GameObject portalKey;

    [Header("Puzzle Status")]
    [SerializeField] private bool puzzleCompleted;
    [SerializeField] private int litLanternCount;

    [Header("Camera Focus")]
[SerializeField] private CatSwitcher catSwitcher;
[SerializeField] private Transform keyCameraFocus;
[SerializeField] private float focusDuration = 2.5f;

    private void Start()
    {
        puzzleCompleted = false;
        litLanternCount = 0;

        if (portalKey != null)
        {
            portalKey.SetActive(false);
        }
    }

    private void Update()
    {
        if (puzzleCompleted)
            return;

        CheckLanterns();
    }

    private void CheckLanterns()
    {
        if (lanterns == null || lanterns.Length == 0)
            return;

        litLanternCount = 0;

        foreach (SpiritLantern lantern in lanterns)
        {
            if (lantern != null && lantern.IsLit)
            {
                litLanternCount++;
            }
        }

        if (litLanternCount == lanterns.Length)
        {
            CompletePuzzle();
        }
    }

    private void CompletePuzzle()
{
    puzzleCompleted = true;

    if (portalKey != null)
    {
        portalKey.SetActive(true);
    }

    if (SoundManager.Instance != null)
    {
        SoundManager.Instance.PlayCollectibleSound();
    }

    if (catSwitcher != null && portalKey != null)
    {
        Transform focusTarget = keyCameraFocus != null
            ? keyCameraFocus
            : portalKey.transform;

        catSwitcher.PanToTarget(
            focusTarget,
            focusDuration
        );
    }

    Debug.Log("All lanterns lit! Portal key revealed.");
}
}