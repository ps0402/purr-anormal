
using UnityEngine;
using UnityEngine.InputSystem;
using Unity.Cinemachine;
using TMPro;
using UnityEngine.SceneManagement;
using System.Collections;

public class CatSwitcher : MonoBehaviour
{
    [Header("Cat Characters")]
    [SerializeField] private MonoBehaviour player1Controller;
    [SerializeField] private MonoBehaviour player2Controller;

    [SerializeField] private Rigidbody2D player1Rb;
    [SerializeField] private Rigidbody2D player2Rb;

    [SerializeField] private Animator player1Animator;
    [SerializeField] private Animator player2Animator;

    [SerializeField] private GameObject player1Sparkles;
    [SerializeField] private GameObject player2Sparkles;

    [SerializeField] private string player1Name = "Bibi";
    [SerializeField] private string player2Name = "Percy";

    private RigidbodyConstraints2D player1OriginalConstraints;
    private RigidbodyConstraints2D player2OriginalConstraints;

    [Header("Tutorial")]
    [SerializeField] private TutorialManager tutorialManager;
    [SerializeField] private TMP_Text catNameText;

    [Header("Camera Follow")]
    [SerializeField] private CinemachineCamera cinemachineCamera;

    [Header("Camera")]
    [SerializeField] private Transform portalCameraTarget;
    [SerializeField] private Transform ghostCameraFocus;
    [SerializeField] private float focusDuration = 3.5f;

    public Transform GhostCameraFocus => ghostCameraFocus;

    private bool isCameraPanning;

    private PlayerControls playerControls;
    private bool player1Active = true;

    private void Awake()
    {
        playerControls = new PlayerControls();
        playerControls.Movement.SwitchCat.performed += OnSwitchCat;
        player1OriginalConstraints = player1Rb.constraints;
        player2OriginalConstraints = player2Rb.constraints;
    }

    private void OnEnable()
    {
        playerControls.Enable();
    }

    private void OnDisable()
    {
        playerControls.Disable();
    }

    private void OnDestroy()
    {
        playerControls.Movement.SwitchCat.performed -= OnSwitchCat;
        playerControls.Dispose();
    }

    private void Start()
    {
        bool isTutorial = SceneManager.GetActiveScene().name == "Tutorial";

        if (isTutorial)
        {
            SwitchCat(true); // Percy
        }
        else
        {
            SwitchCat(false); // Bibi
        }
    }
    private void LateUpdate()
    {
        RefreshInteractionTooltip();
    }

    private void UpdateTutorialCatName()
    {
        if (SceneManager.GetActiveScene().name != "Tutorial")
            return;

        if (catNameText == null)
        {
            Debug.LogError("Cat Name Text is not assigned!");
            return;
        }

        catNameText.text = player1Active ? player1Name : player2Name;

        Debug.Log("Cat name updated to: " + catNameText.text);
    }


    public void SwitchCat(bool p1Active)
    {
        if (p1Active)
        {
            // Activate cat 1
            player1Controller.enabled = true;
            player1Rb.constraints = player1OriginalConstraints;

            // Deactivate cat 2, but allow gravity
            player2Controller.enabled = false;

            player2Rb.linearVelocity = new Vector2(
                0f, player2Rb.linearVelocity.y);

            player2Rb.angularVelocity = 0f;

            player2Rb.constraints =
                RigidbodyConstraints2D.FreezeRotation;

            player2Animator.SetBool("isMoving", false);
            player2Animator.SetBool("isGrounded", true);

           if (!isCameraPanning && cinemachineCamera != null)
{
    cinemachineCamera.Target.TrackingTarget =
        player1Controller.transform;
}
        }
        else
        {
            // Activate cat 2
            player2Controller.enabled = true;
            player2Rb.constraints = player2OriginalConstraints;

            // Deactivate cat 1, but allow gravity
            player1Controller.enabled = false;

            player1Rb.linearVelocity = new Vector2(
                0f, player1Rb.linearVelocity.y);

            player1Rb.angularVelocity = 0f;

            player1Rb.constraints =
                RigidbodyConstraints2D.FreezeRotation;

            player1Animator.SetBool("isMoving", false);
            player1Animator.SetBool("isGrounded", true);

            if (!isCameraPanning && cinemachineCamera != null)
{
    cinemachineCamera.Target.TrackingTarget =
        player2Controller.transform;
}
        }

        player1Active = p1Active;

        // Show sparkles only on the active cat
        player1Sparkles.SetActive(p1Active);
        player2Sparkles.SetActive(!p1Active);

        UpdateTutorialCatName();

        // Update the persistent interaction tooltip
        RefreshInteractionTooltip();
    }

    public void RefreshInteractionTooltip()
    {
        PlayerController activePlayer = ActivePlayerController;

        bool shouldShow =
            activePlayer != null &&
            activePlayer.ShouldShowInteractionTooltip;

        if (shouldShow && PersistentUI.Instance != null)
        {
            PersistentUI.Instance.SetInteractionText(activePlayer.InteractionTooltipMessage);
        }

        ShowInteractionTooltip(shouldShow);
    }

    public Transform ActiveCatTransform
    {
        get
        {
            if (player1Active)
                return player1Controller.transform;
            else
                return player2Controller.transform;
        }
    }
    public PlayerController ActivePlayerController
    {
        get
        {
            return player1Active
                ? player1Controller as PlayerController
                : player2Controller as PlayerController;
        }
    }

    private void OnSwitchCat(InputAction.CallbackContext context)
    {
        if (!context.performed)
            return;

        player1Active = !player1Active;

        SwitchCat(player1Active);

        if (tutorialManager != null)
            tutorialManager.RegisterAction(TutorialAction.SwitchCat);
    }
    public void ShowInteractionTooltip(bool show)
    {
        if (PersistentUI.Instance != null)
        {
            PersistentUI.Instance.ShowInteractionTooltip(show);
        }
    }
    
// Pan to the portal
public void PanToPortal()
{
    PanToTarget(portalCameraTarget, focusDuration);
}

// Pan to a single target using the default duration
public void PanToTarget(Transform target)
{
    PanToTarget(target, focusDuration);
}

// Pan to a single target using a custom duration
public void PanToTarget(Transform target, float time)
{
    PanToTargets(target, null, time, 0f);
}

// Pan to one or two camera targets
public bool PanToTargets(
    Transform firstTarget,
    Transform secondTarget,
    float firstDuration = 2f,
    float secondDuration = 2f)
{
    // Prevent overlapping camera pans
    if (isCameraPanning ||
        cinemachineCamera == null ||
        !isActiveAndEnabled)
    {
        return false;
    }

    // At least one target must be assigned
    if (firstTarget == null && secondTarget == null)
        return false;

    isCameraPanning = true;

    StartCoroutine(
        PanToTargetsRoutine(
            firstTarget,
            secondTarget,
            firstDuration,
            secondDuration
        )
    );

    return true;
}

private IEnumerator PanToTargetsRoutine(
    Transform firstTarget,
    Transform secondTarget,
    float firstDuration,
    float secondDuration)
{
    // Pan to the first camera target
    if (firstTarget != null)
    {
        cinemachineCamera.Target.TrackingTarget =
            firstTarget;

        yield return new WaitForSeconds(
            Mathf.Max(0f, firstDuration)
        );
    }

    // Pan to the optional second camera target
    if (secondTarget != null &&
        secondTarget != firstTarget)
    {
        cinemachineCamera.Target.TrackingTarget =
            secondTarget;

        yield return new WaitForSeconds(
            Mathf.Max(0f, secondDuration)
        );
    }

    // Return to whichever cat is currently active
    cinemachineCamera.Target.TrackingTarget =
        ActiveCatTransform;

    isCameraPanning = false;
}

}
