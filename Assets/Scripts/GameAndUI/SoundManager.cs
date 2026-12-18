
using UnityEngine;
using UnityEngine.Serialization;

public class SoundManager : MonoBehaviour
{
    public static SoundManager Instance;

    [Header("Sound Effects")]
    [SerializeField] private AudioClip jumpSound;
    [SerializeField] private AudioClip collectibleSound;
    [SerializeField] private AudioClip buttonSound;
    [SerializeField] private AudioClip nextLevel;
    [SerializeField] private AudioClip dialogueSound;

    [FormerlySerializedAs("hitSound")]
    [SerializeField] private AudioClip damageSound;

    [SerializeField] private AudioClip attackSound;

    [Header("Sound Effects Audio Source")]
    [SerializeField] private AudioSource audioSource;

    [Header("Background Music")]
    [SerializeField] private AudioSource musicSource;
    [SerializeField] private AudioClip[] backgroundMusic;

    private int currentTrackIndex = -1;

    [RuntimeInitializeOnLoadMethod(
        RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void Initialize()
    {
        if (Instance != null)
            return;

        GameObject prefab =
            Resources.Load<GameObject>("SoundManager");

        if (prefab == null)
        {
            Debug.LogError("SoundManager prefab not found!");
            return;
        }

        Instantiate(prefab);
    }

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;

        DontDestroyOnLoad(gameObject);

        if (audioSource == null)
        {
            audioSource = GetComponent<AudioSource>();
        }

        Debug.Log("SoundManager initialized successfully");
    }

    private void Start()
    {
        if (musicSource != null)
        {
            musicSource.loop = false;
            PlayNextTrack();
        }
    }

    private void Update()
    {
        // Play the next song when the current song ends
        if (musicSource != null &&
            !musicSource.isPlaying &&
            !AudioListener.pause)
        {
            PlayNextTrack();
        }
    }

    private void PlayNextTrack()
    {
        if (musicSource == null ||
            backgroundMusic == null ||
            backgroundMusic.Length == 0)
        {
            return;
        }

        // Advance through the playlist
        // Return to the first track after the last track
        for (int i = 0; i < backgroundMusic.Length; i++)
        {
            currentTrackIndex =
                (currentTrackIndex + 1) %
                backgroundMusic.Length;

            AudioClip nextTrack =
                backgroundMusic[currentTrackIndex];

            if (nextTrack == null)
                continue;

            musicSource.clip = nextTrack;
            musicSource.Play();

            Debug.Log("Now playing: " + nextTrack.name);

            return;
        }
    }

    /*
     * SOUND EFFECTS
     */

    public void PlayJumpSound()
    {
        PlaySound(jumpSound);
    }

    public void PlayCollectibleSound()
    {
        PlaySound(collectibleSound);
    }

    public void PlayButtonSound()
    {
        PlaySound(buttonSound);
    }

    public void PlayNextLevelSound()
    {
        PlaySound(nextLevel);
    }

    public void PlayDialogueSound()
    {
        PlaySound(dialogueSound);
    }

    public void PlayDamageSound()
    {
        PlaySound(damageSound);
    }

    public void PlayAttackSound()
    {
        PlaySound(attackSound);
    }

    private void PlaySound(AudioClip clip)
    {
        if (audioSource != null && clip != null)
        {
            audioSource.PlayOneShot(clip);
        }
    }

    private void OnDestroy()
    {
        if (Instance == this)
        {
            Instance = null;
        }
    }
}
