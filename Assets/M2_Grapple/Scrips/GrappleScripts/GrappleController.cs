using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

// Hero mechanic: aim, fire the rope, pull the player to the anchor.
public class GrappleController : MonoBehaviour
{
    [Header("Data")]
    public GrappleConfigSO config;
    public FloatVariableSO energy;
    public FloatVariableSO pullSpeed;   // 0-1, read by speed FX and reel audio

    [Header("Input")]
    public InputActionReference grappleAction;

    [Header("References")]
    public Transform ropeOrigin;      // hand bone
    public Transform rope;            // cylinder with no collider
    public CharacterAnimationInput movementScript;
    public Animator animator;
    public string attachTrigger = "Jump";

    [Header("Events")]
    public GameEventSO onFire;
    public GameEventSO onAttach;
    public GameEventSO onRelease;
    public GameEventSO onFail;
    public GameEventSO onTargetFound;
    public GameEventSO onTargetLost;
    public GameEventSO onEnergyChanged;

    CharacterController controller;
    Transform cam;
    GrappleTarget aimedTarget;
    Vector3 targetPoint;
    bool hasTarget;
    bool isGrappling;
    bool cancelRequested;
    float lastUseTime = -100f;

    void Awake()
    {
        controller = GetComponent<CharacterController>();
        cam = Camera.main.transform;
        energy.value = config.maxEnergy;
        SetPullSpeed(0f);
        rope.gameObject.SetActive(false);
    }

    void Start()
    {
        onEnergyChanged.Raise();
        onTargetLost.Raise();
    }

    void OnEnable()
    {
        grappleAction.action.Enable();
        grappleAction.action.performed += OnGrapplePressed;
    }

    void OnDisable()
    {
        grappleAction.action.performed -= OnGrapplePressed;
        if (isGrappling)
        {
            StopAllCoroutines();
            rope.gameObject.SetActive(false);
            ResumeMovement();
            isGrappling = false;
        }
    }

    void Update()
    {
        if (!isGrappling)
        {
            UpdateAim();
            RegenerateEnergy();
        }
    }

    // Raycast from the camera centre, filtered to the Grappleable layer 
    void UpdateAim()
    {
        bool found = false;
        GrappleTarget newTarget = null;
        float rayLength = config.maxRange + Vector3.Distance(cam.position, ropeOrigin.position);

        if (Physics.Raycast(cam.position, cam.forward, out RaycastHit hit, rayLength, config.grappleLayers))
        {
            bool inRange = Vector3.Distance(ropeOrigin.position, hit.point) <= config.maxRange;
            if (inRange && !IsBlocked(hit))
            {
                found = true;
                targetPoint = hit.point;
                newTarget = hit.collider.GetComponent<GrappleTarget>();
            }
        }

        if (found != hasTarget)
        {
            hasTarget = found;
            if (hasTarget) onTargetFound.Raise();
            else onTargetLost.Raise();
        }

        if (newTarget != aimedTarget)
        {
            if (aimedTarget != null) aimedTarget.SetAimed(false);
            aimedTarget = newTarget;
            if (aimedTarget != null) aimedTarget.SetAimed(true);
        }
    }

    // True if something other than the target sits between the hand and the hit point.
    bool IsBlocked(RaycastHit hit)
    {
        Vector3 toPoint = hit.point - ropeOrigin.position;
        if (Physics.Raycast(ropeOrigin.position, toPoint.normalized, out RaycastHit block, toPoint.magnitude - 0.1f))
            return block.collider != hit.collider && block.collider != controller;
        return false;
    }

    void OnGrapplePressed(InputAction.CallbackContext context)
    {
        if (isGrappling)
        {
            cancelRequested = true;
            return;
        }

        if (Time.time < lastUseTime + config.cooldown) return;

        if (!hasTarget || energy.value < config.energyCost)
        {
            onFail.Raise();
            return;
        }

        energy.value -= config.energyCost;
        lastUseTime = Time.time;
        onEnergyChanged.Raise();
        StartCoroutine(GrappleRoutine(targetPoint, aimedTarget));
    }

    IEnumerator GrappleRoutine(Vector3 anchor, GrappleTarget target)
    {
        isGrappling = true;
        cancelRequested = false;

        if (aimedTarget != null) aimedTarget.SetAimed(false);
        aimedTarget = null;
        hasTarget = false;
        onTargetLost.Raise();

        onFire.Raise();
        rope.gameObject.SetActive(true);

        // 1. Rope travels out to the anchor
        Vector3 tip = ropeOrigin.position;
        while (tip != anchor && !cancelRequested)
        {
            tip = Vector3.MoveTowards(tip, anchor, config.ropeSpeed * Time.deltaTime);
            DrawRope(ropeOrigin.position, tip);
            yield return null;
        }

        // 2. Attach, then pull the player in
        bool attached = !cancelRequested;
        Vector3 pullVelocity = Vector3.zero;
        if (attached)
        {
            onAttach.Raise();
            if (target != null) target.Flash();
            if (config.impactPrefab != null) Instantiate(config.impactPrefab, anchor, Quaternion.identity);
            if (animator != null && attachTrigger != "") animator.SetTrigger(attachTrigger);
            PauseMovement();

            float speed = 0f;
            float timer = 0f;
            bool stuck = false;

            while (!cancelRequested && !stuck && timer < config.maxPullTime &&
                   Vector3.Distance(transform.position + controller.center, anchor) > config.stopDistance)
            {
                timer += Time.deltaTime;
                speed = Mathf.MoveTowards(speed, config.pullSpeed, config.pullAcceleration * Time.deltaTime);

                Vector3 direction = (anchor - (transform.position + controller.center)).normalized;
                Vector3 before = transform.position;
                pullVelocity = direction * speed;
                SetPullSpeed(speed / config.pullSpeed);
                controller.Move(pullVelocity * Time.deltaTime);

                // Blocked by geometry: moved far less than expected
                float moved = Vector3.Distance(before, transform.position);
                if (timer > 0.15f && moved < speed * Time.deltaTime * 0.2f) stuck = true;

                DrawRope(ropeOrigin.position, anchor);
                yield return null;
            }
        }

        rope.gameObject.SetActive(false);
        SetPullSpeed(0f);
        ResumeMovement();
        isGrappling = false;
        onRelease.Raise();

        // 3. Carry some momentum, fading out (release curve)
        if (attached)
        {
            Vector3 carry = pullVelocity * config.exitMomentum + Vector3.up * config.exitUpBoost;
            float t = 0f;
            while (t < config.momentumTime && !isGrappling)
            {
                t += Time.deltaTime;
                controller.Move(Vector3.Lerp(carry, Vector3.zero, t / config.momentumTime) * Time.deltaTime);
                yield return null;
            }
        }
    }

    // Translate, rotate and scale a cylinder between two points (Unity's cylinder is 2 units tall).
    void DrawRope(Vector3 start, Vector3 end)
    {
        Vector3 offset = end - start;
        rope.position = start + offset * 0.5f;
        rope.up = offset.normalized;
        rope.localScale = new Vector3(config.ropeThickness, offset.magnitude * 0.5f, config.ropeThickness);
    }

    void SetPullSpeed(float amount)
    {
        if (pullSpeed != null) pullSpeed.value = amount;
    }

    void PauseMovement()
    {
        if (movementScript == null) return;
        movementScript.enabled = false;

        // Stop looping footsteps left playing by the movement script
        foreach (AudioSource source in GetComponents<AudioSource>())
        {
            if (source.loop) source.Stop();
        }
    }

    void ResumeMovement()
    {
        if (movementScript != null) movementScript.enabled = true;
    }

    // Balancing loop: energy refills toward max after a short delay.
    void RegenerateEnergy()
    {
        if (energy.value < config.maxEnergy && Time.time > lastUseTime + config.regenDelay)
        {
            energy.value = Mathf.Min(config.maxEnergy, energy.value + config.regenPerSecond * Time.deltaTime);
            onEnergyChanged.Raise();
        }
    }

    void OnDrawGizmosSelected()
    {
        if (config == null || ropeOrigin == null) return;

        Gizmos.color = Color.cyan;
        Gizmos.DrawWireSphere(ropeOrigin.position, config.maxRange);

        if (hasTarget)
        {
            Gizmos.color = Color.green;
            Gizmos.DrawLine(ropeOrigin.position, targetPoint);
        }
    }
}
