
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class PortalTransport : MonoBehaviour, IInteractable
{
    [Header("Portal References")]
    [SerializeField] private GameObject portalParticles;

    [Header("Tutorial Settings")]
    [SerializeField] private string tutorialSceneName = "Tutorial";

    [Header("Key Requirements")]
    [Min(1)]
    [SerializeField] private int requiredKeys = 1;

    [SerializeField] private int collectedKeys = 0;

    private Animator portalAnim;
    private PlayerController nearbyPlayer;

    private bool winStarted = false;

    [Header("Ghost Tracking")]
    [SerializeField] private int ghostsInLevel = 1;

    public int RequiredKeys => requiredKeys;
    public int CollectedKeys => collectedKeys;

    public bool HasAllKeys =>
        collectedKeys >= requiredKeys;

    private void Awake()
    {
        portalAnim = GetComponentInParent<Animator>();

        collectedKeys = 0;
    }

    public void CollectKey()
    {
        if (collectedKeys >= requiredKeys)
            return;

        collectedKeys++;

        Debug.Log(
            "Keys collected: " +
            collectedKeys + " / " + requiredKeys
        );

        if (HasAllKeys)
        {
            Debug.Log("All keys collected! Portal unlocked!");
        }
    }

    // Preserve compatibility with existing scripts
    public void UnlockPortal()
    {
        collectedKeys = requiredKeys;

        Debug.Log("Portal unlocked!");
    }

    public void Interact()
    {
        Debug.Log("Portal Interact() called!");

        if (winStarted)
            return;

        string currentScene =
            SceneManager.GetActiveScene().name;

        bool isTutorial =
            currentScene == tutorialSceneName;

        // Tutorial keeps its original behavior
        if (HasAllKeys || isTutorial)
        {
            Debug.Log(
                "Portal requirements met. Starting win sequence!"
            );

            winStarted = true;

            if (nearbyPlayer != null)
            {
                Renderer playerRenderer =
                    nearbyPlayer.GetComponent<Renderer>();

                if (playerRenderer != null)
                    playerRenderer.enabled = false;
            }

            if (portalParticles != null)
            {
                Instantiate(
                    portalParticles,
                    transform.position,
                    Quaternion.identity
                );
            }

            SoundManager.Instance.PlayNextLevelSound();

            PlayWinRoutine();
        }
        else
        {
            int remainingKeys =
                requiredKeys - collectedKeys;

            Debug.Log(
                "Portal locked! You still need " +
                remainingKeys + " key(s)."
            );
        }
    }

    public void SetNearbyPlayer(PlayerController player)
    {
        nearbyPlayer = player;
    }

    public void ClearNearbyPlayer(PlayerController player)
    {
        if (nearbyPlayer == player)
            nearbyPlayer = null;
    }

    public void PlayWinRoutine()
    {
        StartCoroutine(WinRoutine());
    }

    private IEnumerator WinRoutine()
    {
        if (portalAnim != null)
            portalAnim.SetTrigger("takePortal");

        yield return new WaitForSeconds(2f);

        Debug.Log(
            "Save files location: " +
            Application.persistentDataPath
        );

        int currentSceneIndex =
            SceneManager.GetActiveScene().buildIndex;

        LevelProgressManager.CompleteLevel(
            currentSceneIndex,
            ghostsInLevel
        );

        LevelProgressManager.LoadNextLevel();
    }
}
