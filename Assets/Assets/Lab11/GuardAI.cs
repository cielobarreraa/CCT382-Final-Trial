using UnityEngine;
using UnityEngine.AI;
using UnityEngine.Events;

public enum AIState { Patrol, Alert, Investigate, Chase, Attack }

public class GuardAI : MonoBehaviour
{
    public AIState state = AIState.Patrol;

    // References
    public Transform player;
    public Transform[] waypoints;
    public LayerMask sightMask;             // tick everything except Enemy and Ignore Raycast

    // Vision
    public float visionRange = 12f;
    public float fieldOfView = 90f;

    // Patrol
    public float waitAtWaypoint = 2f;
    public float lookTurnSpeed = 60f;

    // Alert
    public float alertRiseSpeed = 0.6f;
    public float alertFallSpeed = 0.4f;
    public FloatVariableSO alertLevel;      // 0 to 1, shown on the HUD
    public GameEventSO onAlertChanged;

    // Investigate
    public float searchTime = 4f;

    // Chase
    public float loseSightTime = 2f;

    // Attack
    public float attackRange = 1.5f;
    public float windUpTime = 0.6f;
    public float attackDamage = 34f;
    public float attackCooldown = 1f;
    public FloatVariableSO playerHealth;
    public GameEventSO onHealthChanged;

    // Reactions per state (wire up in the Inspector, e.g. material, speed, sound)
    public UnityEvent onPatrol;
    public UnityEvent onAlert;
    public UnityEvent onInvestigate;
    public UnityEvent onChase;
    public UnityEvent onAttack;

    NavMeshAgent agent;
    int waypointIndex;
    Vector3 lastKnownPosition;
    float alert;
    float stateTimer;
    float timeSinceSeen;
    float waitTimer;
    float searchTimer;
    float cooldownTimer;

    void Start()
    {
        agent = GetComponent<NavMeshAgent>();
        SetAlert(0f);
        ChangeState(AIState.Patrol);
    }

    void Update()
    {
        bool canSee = CanSeePlayer();

        if (canSee)
        {
            lastKnownPosition = player.position;
            timeSinceSeen = 0f;
        }
        else
        {
            timeSinceSeen += Time.deltaTime;
        }

        stateTimer += Time.deltaTime;
        if (cooldownTimer > 0f) cooldownTimer -= Time.deltaTime;

        // Exactly one state runs each frame
        if (state == AIState.Patrol)
            Patrol(canSee);
        else if (state == AIState.Alert)
            Alert(canSee);
        else if (state == AIState.Investigate)
            Investigate(canSee);
        else if (state == AIState.Chase)
            Chase();
        else
            Attack();
    }

    void ChangeState(AIState newState)
    {
        state = newState;
        stateTimer = 0f;

        if (newState == AIState.Patrol)
        {
            onPatrol.Invoke();
        }
        else if (newState == AIState.Alert)
        {
            agent.SetDestination(transform.position);   // stand still
            onAlert.Invoke();
        }
        else if (newState == AIState.Investigate)
        {
            agent.SetDestination(lastKnownPosition);
            searchTimer = 0f;
            onInvestigate.Invoke();
        }
        else if (newState == AIState.Chase)
        {
            SetAlert(1f);
            onChase.Invoke();
        }
        else
        {
            agent.SetDestination(transform.position);
            onAttack.Invoke();
        }
    }

    // Walks the waypoints, pausing to look around. Seeing the player only makes it suspicious.
    void Patrol(bool canSee)
    {
        if (canSee)
        {
            ChangeState(AIState.Alert);
            return;
        }

        SetAlert(alert - alertFallSpeed * Time.deltaTime);
        if (waypoints.Length == 0) return;

        if (waitTimer > 0f)
        {
            waitTimer -= Time.deltaTime;
            transform.Rotate(Vector3.up * lookTurnSpeed * Time.deltaTime);
            return;
        }

        agent.SetDestination(waypoints[waypointIndex].position);

        if (!agent.pathPending && agent.remainingDistance < 0.5f)
        {
            waitTimer = waitAtWaypoint;
            waypointIndex = (waypointIndex + 1) % waypoints.Length;
        }
    }

    // Stops and stares. The alert meter fills while the player stays visible, faster up close.
    void Alert(bool canSee)
    {
        if (canSee)
        {
            float distance = Vector3.Distance(transform.position, player.position);
            float closeness = 1f - distance / visionRange;
            SetAlert(alert + alertRiseSpeed * (1f + closeness * 2f) * Time.deltaTime);

            if (alert >= 1f) ChangeState(AIState.Chase);
        }
        else
        {
            SetAlert(alert - alertFallSpeed * Time.deltaTime);
            if (timeSinceSeen > 1f) ChangeState(AIState.Investigate);
        }
    }

    // Goes to where the player was last seen and searches. Stays suspicious, so it reacts faster.
    void Investigate(bool canSee)
    {
        if (canSee)
        {
            ChangeState(AIState.Alert);
            return;
        }

        if (!agent.pathPending && agent.remainingDistance < 0.5f)
        {
            transform.Rotate(Vector3.up * lookTurnSpeed * 2f * Time.deltaTime);
            searchTimer += Time.deltaTime;

            if (searchTimer > searchTime) ChangeState(AIState.Patrol);
        }
    }

    // Runs at the player. Attacks in range, investigates if it loses them.
    void Chase()
    {
        agent.SetDestination(lastKnownPosition);

        float distance = Vector3.Distance(transform.position, player.position);
        if (distance <= attackRange && cooldownTimer <= 0f)
        {
            ChangeState(AIState.Attack);
            return;
        }

        if (timeSinceSeen > loseSightTime) ChangeState(AIState.Investigate);
    }

    // Stands still in the attack colour (the telegraph), then hits only if the player is still close.
    void Attack()
    {
        if (stateTimer < windUpTime) return;

        float distance = Vector3.Distance(transform.position, player.position);
        if (distance <= attackRange * 1.2f) DamagePlayer();

        cooldownTimer = attackCooldown;
        ChangeState(AIState.Chase);
    }

    bool CanSeePlayer()
    {
        if (player == null) return false;

        Vector3 eyes = transform.position + Vector3.up;
        Vector3 target = player.position + Vector3.up;
        Vector3 directionToPlayer = target - eyes;

        // 1. Close enough
        float distance = Vector3.Distance(eyes, target);
        if (distance > visionRange) return false;

        // 2. Within the cone
        float angle = Vector3.Angle(transform.forward, directionToPlayer);
        if (angle > fieldOfView / 2f) return false;

        // 3. Nothing blocking
        if (Physics.Raycast(eyes, directionToPlayer, out RaycastHit hit, visionRange, sightMask)
            && hit.transform == player)
            return true;

        return false;
    }

    void DamagePlayer()
    {
        if (playerHealth == null) return;

        playerHealth.value -= attackDamage;
        if (onHealthChanged != null) onHealthChanged.Raise();
    }

    void SetAlert(float newValue)
    {
        if (newValue < 0f) newValue = 0f;
        if (newValue > 1f) newValue = 1f;
        if (newValue == alert && stateTimer > 0f) return;

        alert = newValue;
        if (alertLevel != null) alertLevel.value = alert;
        if (onAlertChanged != null) onAlertChanged.Raise();
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.DrawWireSphere(transform.position, visionRange);
        Gizmos.DrawWireSphere(transform.position, attackRange);
    }
}
