
using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    [Header("Movement")]
    [SerializeField] private float moveSpeed = 5f;
    [SerializeField] private float jumpForce = 12f;

    [Header("Ground Check")]
    [SerializeField] private Transform groundCheck;
    [SerializeField] private float groundCheckRadius = 0.2f;
    [SerializeField] private LayerMask groundLayer;

    [Header("Better Jump")]
    [SerializeField] private float fallMultiplier = 2.5f;
    [SerializeField] private float lowJumpMultiplier = 2f;

    [SerializeField] private int amountOfJumps = 1;
    [SerializeField] private int jumpsRemaining;

    [Header("Tutorial")]
    [SerializeField] private TutorialManager tutorialManager;

    [Header("Damage and Attack")]
    [SerializeField] private bool isDamaged;
    public PlayerCombat playerCombat;
    private bool isKnockedBack;



    [SerializeField] private CatSwitcher catSwitcher;

    private PlayerControls playerControls;
    private IInteractable nearbyInteractable;

    private Vector2 movement;

    private Rigidbody2D rigidbody;
    private bool isGrounded;
    private bool isTouchingButton;
    private bool wasMoving;

    private Animator playerAnimator;
    private SpriteRenderer spriteRenderer;



    private void Awake()
    {
        playerControls = new PlayerControls();

        rigidbody = GetComponent<Rigidbody2D>();
        playerAnimator = GetComponent<Animator>();
        spriteRenderer = GetComponent<SpriteRenderer>();

        playerControls.Movement.Interact.performed += OnInteract;
        playerControls.Movement.Jump.performed += OnJump;
    }

    private void OnEnable()
    {
        playerControls.Enable();
    }

    private void OnDisable()
    {
        playerControls.Disable();
    }

    private void Update()
    {
        PlayerInput();
        CheckIsGrounded();
        HandleVariableJump();
        UpdateAnimations();
        FlipSprite();
        ResetJumps();
        Attack();
    }

    private void FixedUpdate()
    {
        if (isKnockedBack == false)
        {
            Move();
        }
        HandleBetterFall();
    }


    /*
     * ANIMATOR
     */

    private void UpdateAnimations()
    {
        playerAnimator.SetFloat("moveX", movement.x);
        playerAnimator.SetBool("isGrounded", isGrounded);
        playerAnimator.SetBool("isMoving", movement.x != 0);
    }

    /*
     * INPUT, INTERACTION, & ACTION REGISTERING
     */

    private void PlayerInput()
    {
        movement = playerControls.Movement.Move.ReadValue<Vector2>();

        bool isMoving = movement.x != 0;

        if (isMoving && !wasMoving)
        {
            if (tutorialManager != null)
            {
                tutorialManager.RegisterAction(TutorialAction.Move);
            }
        }

        wasMoving = isMoving;
    }
    private void OnInteract(InputAction.CallbackContext context)
    {
        if (tutorialManager != null)
        {
            tutorialManager.RegisterAction(TutorialAction.Interact);
        }

        if (HasNearbyInteractable)
        {
            nearbyInteractable.Interact();
        }

        if (catSwitcher != null)
        {
            catSwitcher.RefreshInteractionTooltip();
        }
    }
    public bool HasNearbyInteractable
    {
        get
        {
            if (nearbyInteractable == null)
                return false;

            if (nearbyInteractable is UnityEngine.Object unityObject)
                return unityObject != null;

            return true;
        }
    }
public bool ShouldShowInteractionTooltip
{
    get
    {
        if (!HasNearbyInteractable)
            return false;

        if (nearbyInteractable is WispFollower wisp)
        {
            return wisp.ShouldShowTooltip(this);
        }

        return true;
    }
}
public string InteractionTooltipMessage
{
    get
    {
        if (HasNearbyInteractable &&
            nearbyInteractable is WispFollower wisp)
        {
            if (wisp.IsFollowingPlayer(this))
            {
                return "Press <color=#83BDB5>W</color> to drop off the wisp";
            }

            return "Press <color=#83BDB5>W</color> to guide the wisp";
        }

        return "Press <color=#83BDB5>W</color> to interact";
    }
}
    public void SetNearbyInteractable(IInteractable interactable)
    {
        nearbyInteractable = interactable;

        if (catSwitcher != null &&
            catSwitcher.ActivePlayerController == this)
        {
            catSwitcher.RefreshInteractionTooltip();
        }
    }

    public void ClearNearbyInteractable(IInteractable interactable)
    {
        if (nearbyInteractable == interactable)
        {
            nearbyInteractable = null;

            if (catSwitcher != null &&
                catSwitcher.ActivePlayerController == this)
            {
                catSwitcher.RefreshInteractionTooltip();
            }
        }
    }
    public void RegisterCatSwitch()
    {
        if (tutorialManager != null)
        {
            tutorialManager.RegisterAction(TutorialAction.SwitchCat);
        }
    }

    public void SetTouchingButton(bool touching)
    {
        isTouchingButton = touching;
        playerAnimator.SetBool("isTouchingButton", isTouchingButton);
    }

    /*
     * MOVEMENT
     */
    private void CheckIsGrounded()
    {
        isGrounded = Physics2D.OverlapCircle(
            groundCheck.position,
            groundCheckRadius,
            groundLayer
        );
    }

    private void Move()
    {
        rigidbody.linearVelocity = new Vector2(
            movement.x * moveSpeed,
            rigidbody.linearVelocity.y
        );
    }

    private void OnJump(InputAction.CallbackContext context)
    {
        CheckIsGrounded();

        if (isGrounded)
            ResetJumps();

        if (jumpsRemaining > 0)
        {
            if (!isGrounded)
            {
                playerAnimator.SetTrigger("doubleJump");
            }

            rigidbody.linearVelocity = new Vector2(
                rigidbody.linearVelocity.x,
                jumpForce
            );

            jumpsRemaining--;

            SoundManager.Instance.PlayJumpSound();

            if (tutorialManager != null)
            {
                Debug.Log("Jump registered with TutorialManager!");
                tutorialManager.RegisterAction(TutorialAction.Jump);
            }
        }
    }

    private void ResetJumps()
    {
        if (isGrounded)
        {
            jumpsRemaining = amountOfJumps;
        }
    }

    private void HandleBetterFall()
    {
        if (rigidbody.linearVelocity.y < 0)
        {
            rigidbody.linearVelocity +=
                fallMultiplier * Time.fixedDeltaTime *
                Physics2D.gravity * Vector2.up;
        }
    }

    private void HandleVariableJump()
    {
        bool releasedJumpEarly =
            rigidbody.linearVelocity.y > 0 &&
            !playerControls.Movement.Jump.IsPressed();

        if (releasedJumpEarly)
        {
            rigidbody.linearVelocity +=
                Vector2.up * Physics2D.gravity.y *
                lowJumpMultiplier * Time.fixedDeltaTime;
        }
    }

    private void FlipSprite()
    {
        if (movement.x < 0)
        {
            spriteRenderer.flipX = true;
        }
        else if (movement.x > 0)
        {
            spriteRenderer.flipX = false;
        }
    }

    public bool IsGrounded()
    {
        return isGrounded;
    }


    /*
     * COMBAT
     */
    private void Attack()
    {
        if (Time.timeScale == 0f)
            return;

        if (playerControls.Movement.Attack.WasPressedThisFrame())
        {
            if (playerCombat != null)
            {
                playerCombat.Attack();

                if (tutorialManager != null)
                {
                    tutorialManager.RegisterAction(TutorialAction.Attack);
                }
            }
        }
    }

    public void Knockback(Transform enemy, float force, float stunTime)
    {
        //disable player movement
        isKnockedBack = true;

        //apply velocity
        Vector2 direction = (transform.position - enemy.position).normalized;
        rigidbody.linearVelocity = direction * force;
        StartCoroutine(KnockbackCounter(stunTime));
    }
    IEnumerator KnockbackCounter(float stunTime)
    {
        yield return new WaitForSeconds(stunTime);
        rigidbody.linearVelocity = Vector2.zero;
        isKnockedBack = false;
    }





}
