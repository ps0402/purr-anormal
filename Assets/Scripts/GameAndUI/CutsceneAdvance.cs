using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;
using UnityEngine.InputSystem;
using System.Collections.Generic;

public class CutsceneAdvance : MonoBehaviour
{
    [Header("Cutscene References")]
    [SerializeField] private PlayableDirector director;
    [SerializeField] private CutsceneNarration narration;

    private List<SignalEmitter> dialogueSignals = new();

    private void Start()
    {
        if (director == null)
            director = GetComponent<PlayableDirector>();

        if (director == null || narration == null)
        {
            Debug.LogError("Cutscene references are missing!");
            return;
        }

        TimelineAsset timeline =
            director.playableAsset as TimelineAsset;

        if (timeline == null)
            return;

        if (timeline.markerTrack != null)
            FindSignals(timeline.markerTrack);

        foreach (TrackAsset track in timeline.GetRootTracks())
            FindSignals(track);

        dialogueSignals.Sort(
            (a, b) => a.time.CompareTo(b.time));

        Debug.Log("Dialogue signals found: " +
            dialogueSignals.Count);
    }

    private void FindSignals(TrackAsset track)
    {
        foreach (IMarker marker in track.GetMarkers())
        {
            if (marker is SignalEmitter signal &&
                signal.asset != null)
            {
                if (signal.asset.name.StartsWith("Narration"))
                {
                    if (!dialogueSignals.Contains(signal))
                        dialogueSignals.Add(signal);
                }
            }
        }

        foreach (TrackAsset child in track.GetChildTracks())
            FindSignals(child);
    }

    private void Update()
    {
        if (Keyboard.current == null)
            return;

        if (Keyboard.current.wKey.wasPressedThisFrame ||
            Keyboard.current.spaceKey.wasPressedThisFrame)
        {
            AdvanceDialogue();
        }
    }

    public void AdvanceDialogue()
    {
        if (director == null || narration == null)
            return;

        foreach (SignalEmitter signal in dialogueSignals)
        {
            if (signal.time > director.time + 0.05)
            {
                string number = signal.asset.name.Substring(9);

                if (!int.TryParse(number, out int index))
                    continue;

                // Move the Timeline to the next dialogue
                director.Pause();
                director.time = signal.time + 0.05;

                if (director.playableGraph.IsValid())
                {
                    director.playableGraph.GetRootPlayable(0)
                        .SetTime(director.time);
                }

                director.Evaluate();

                // Update the narration directly
                narration.ShowNarration(index + 1);

                // Resume Timeline playback
                director.Resume();

                Debug.Log("Advanced to: " + signal.asset.name +
                    " | Timeline time: " + director.time);

                return;
            }
        }
    }
}