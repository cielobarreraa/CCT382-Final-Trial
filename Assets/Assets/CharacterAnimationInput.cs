using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Animator))]
[RequireComponent(typeof(CharacterController))]
public class CharacterAnimationInput : MonoBehaviour
{
    [Header("Input Actions")]
    [SerializeField] InputActionReference moveAction;
    [SerializeField] InputActionReference sprintAction;
    [SerializeField] InputActionReference jumpAction;
    [SerializeField] InputActionReference crouchAction;

    [Header("Camera")]
    [Tooltip("Leave empty to use the Main Camera automatically.")]
    [SerializeField] Transform cameraTransform;
    [SerializeField] float turnSpeed = 720f; // degrees per second

    [Header("Animation")]
    [SerializeField] float dampTime = 0.1f;

    [Header("Movement Speeds (units per second)")]
    [SerializeField] float walkSpeed = 2f;
    [SerializeField] float runSpeed = 5f;
    [SerializeField] float crouchSpeed = 1.2f;

    [Header("Jump & Gravity")]
    [SerializeField] float jumpHeight = 1.2f;     // meters
    [SerializeField] float gravity = -20f;        // more negative = snappier fall
    [SerializeField] float coyoteTime = 0.1f;     // grace period after leaving a ledge
    [SerializeField] float jumpBufferTime = 0.1f; // grace period if jump pressed just before landing

    [Header("Crouch Collider")]
    [SerializeField] float standHeight = 1.9f;
    [Tooltip("Very short hitbox for crouching. Unity won't allow less than 2x the radius.")]
    [SerializeField] float crouchHeight = 0.7f;
    [SerializeField] float crouchTransitionSpeed = 15f;
    [Tooltip("Smaller skin width = less invisible padding around the capsule.")]
    [SerializeField] float skinWidth = 0.02f;

    [Header("Effects")]
    [Tooltip("Particle System at his feet. Plays only while running on the ground.")]
    [SerializeField] ParticleSystem runDust;
    [SerializeField] float dustRateOverTime = 20f;

    [Header("Audio")]
    [Tooltip("Looping footstep sound while walking.")]
    [SerializeField] AudioClip walkClip;
    [Tooltip("Looping footstep sound while running.")]
    [SerializeField] AudioClip runClip;
    [Tooltip("Played once when he jumps.")]
    [SerializeField] AudioClip jumpClip;
    [SerializeField, Range(0f, 1f)] float walkVolume = 0.5f;
    [SerializeField, Range(0f, 1f)] float runVolume = 0.8f;
    [SerializeField, Range(0f, 1f)] float jumpVolume = 1f;

    Animator animator;
    CharacterController controller;
    AudioSource footstepSource; // loops walk/run
    AudioSource sfxSource;      // one-shots (jump)

    float verticalVelocity;
    float lastGroundedTime;
    float lastJumpPressedTime = -10f;

    static readonly int MoveX = Animator.StringToHash("MoveX");
    static readonly int MoveY = Animator.StringToHash("MoveY");
    static readonly int JumpTrigger = Animator.StringToHash("Jump");
    static readonly int IsCrouching = Animator.StringToHash("IsCrouching");

    void Awake()
    {
        animator = GetComponent<Animator>();
        controller = GetComponent<CharacterController>();
        animator.applyRootMotion = false; // the script moves the character instead

        controller.skinWidth = skinWidth;
        controller.radius = 0.3f;
        controller.height = standHeight;
        controller.center = new Vector3(0f, standHeight * 0.5f, 0f);

        // Audio sources are created automatically, nothing to add by hand
        footstepSource = gameObject.AddComponent<AudioSource>();
        footstepSource.loop = true;
        footstepSource.playOnAwake = false;
        footstepSource.spatialBlend = 0f; // 2D sound

        sfxSource = gameObject.AddComponent<AudioSource>();
        sfxSource.loop = false;
        sfxSource.playOnAwake = false;
        sfxSource.spatialBlend = 0f;

        if (cameraTransform == null && Camera.main != null)
            cameraTransform = Camera.main.transform;

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    void OnEnable()
    {
        moveAction.action.Enable();
        sprintAction.action.Enable();
        jumpAction.action.Enable();
        crouchAction.action.Enable();
    }

    void OnDisable()
    {
        moveAction.action.Disable();
        sprintAction.action.Disable();
        jumpAction.action.Disable();
        crouchAction.action.Disable();
    }

    void Update()
    {
        // Turn the character to face the direction the camera is looking (yaw only)
        if (cameraTransform != null)
        {
            Quaternion target = Quaternion.Euler(0f, cameraTransform.eulerAngles.y, 0f);
            transform.rotation = Quaternion.RotateTowards(transform.rotation, target, turnSpeed * Time.deltaTime);
        }

        Vector2 input = moveAction.action.ReadValue<Vector2>();
        bool crouching = crouchAction.action.IsPressed();

        // Stay crouched if there's something above his head
        if (!crouching && controller.height < standHeight - 0.01f && !CanStandUp())
            crouching = true;

        // Smoothly resize the controller, keeping the bottom of the capsule at his feet
        float targetHeight = crouching ? crouchHeight : standHeight;
        controller.height = Mathf.Lerp(controller.height, targetHeight, crouchTransitionSpeed * Time.deltaTime);
        controller.center = new Vector3(0f, controller.height * 0.5f, 0f);

        bool sprinting = sprintAction.action.IsPressed() && !crouching;

        // Animation: walk = magnitude 1, run = magnitude 2
        Vector2 animMove = sprinting ? input * 2f : input;
        animator.SetFloat(MoveX, animMove.x, dampTime, Time.deltaTime);
        animator.SetFloat(MoveY, animMove.y, dampTime, Time.deltaTime);

        // --- Ground check ---
        bool grounded = controller.isGrounded;
        if (grounded)
        {
            lastGroundedTime = Time.time;
            if (verticalVelocity < 0f)
                verticalVelocity = -2f; // small downward push keeps him stuck to the ground
        }

        bool moving = input.sqrMagnitude > 0.01f;

        // --- Run dust (only while sprinting, moving and on the ground) ---
        UpdateRunDust(sprinting && grounded && moving);

        // --- Footsteps (walk/run loops, silent when crouching or in the air) ---
        UpdateFootsteps(grounded && moving && !crouching, sprinting);

        // --- Jump ---
        if (jumpAction.action.WasPressedThisFrame())
            lastJumpPressedTime = Time.time;

        bool canJump = Time.time - lastGroundedTime <= coyoteTime;
        bool wantsJump = Time.time - lastJumpPressedTime <= jumpBufferTime;

        if (canJump && wantsJump && !crouching)
        {
            verticalVelocity = Mathf.Sqrt(jumpHeight * -2f * gravity);
            animator.SetTrigger(JumpTrigger);
            lastJumpPressedTime = -10f;   // consume the press
            lastGroundedTime = -10f;      // no double jump from coyote time

            if (jumpClip != null)
                sfxSource.PlayOneShot(jumpClip, jumpVolume);
        }

        // --- Gravity ---
        verticalVelocity += gravity * Time.deltaTime;

        // --- Horizontal movement (relative to where the character faces) ---
        float speed = crouching ? crouchSpeed : (sprinting ? runSpeed : walkSpeed);
        Vector3 direction = new Vector3(input.x, 0f, input.y);
        direction = Vector3.ClampMagnitude(direction, 1f); // no faster diagonals
        Vector3 horizontal = transform.TransformDirection(direction) * speed;

        // --- Apply everything in a single Move call ---
        Vector3 velocity = horizontal + Vector3.up * verticalVelocity;
        controller.Move(velocity * Time.deltaTime);

        // Crouch (hold to crouch)
        animator.SetBool(IsCrouching, crouching);
    }

    void UpdateFootsteps(bool shouldPlay, bool sprinting)
    {
        AudioClip wanted = sprinting ? runClip : walkClip;

        if (!shouldPlay || wanted == null)
        {
            if (footstepSource.isPlaying)
                footstepSource.Stop();
            return;
        }

        // Each loop has its own volume (updates live, so you can tweak it in Play mode)
        footstepSource.volume = sprinting ? runVolume : walkVolume;

        // Switch between walk and run loops, or start playing if stopped
        if (footstepSource.clip != wanted || !footstepSource.isPlaying)
        {
            footstepSource.clip = wanted;
            footstepSource.Play();
        }
    }

    void UpdateRunDust(bool shouldEmit)
    {
        if (runDust == null) return;

        var emission = runDust.emission;
        emission.rateOverTime = shouldEmit ? dustRateOverTime : 0f;

        if (shouldEmit && !runDust.isPlaying)
            runDust.Play();
        // When shouldEmit is false the rate is 0, so existing dust fades out naturally.
    }

    bool CanStandUp()
    {
        float radius = controller.radius * 0.9f;
        Vector3 origin = transform.position + Vector3.up * (controller.height - controller.radius);
        float distance = standHeight - controller.height + 0.05f;
        return !Physics.SphereCast(origin, radius, Vector3.up, out _, distance,
                                   ~0, QueryTriggerInteraction.Ignore);
    }
}