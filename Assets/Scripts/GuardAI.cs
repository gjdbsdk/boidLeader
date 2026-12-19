using System.Collections;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

public class GuardAI : MonoBehaviour
{
    public enum State { Patrol, Chase }
    public State currentState = State.Patrol;

    [Header("순찰 설정 (Patrol)")]
    public Transform[] waypoints;
    public float patrolSpeed = 2.5f;
    public float waitTime = 1.5f;

    [Header("추적 설정 (Chase)")]
    public float chaseSpeed = 5.5f;
    public float loseSightTime = 6.0f;
    public float catchDistance = 1.3f;

    [Header("감각 설정 - 시야 & 근접 (Sight & Touch)")]
    public Transform player;
    public float viewDistance = 15f;
    public float viewAngle = 110f;
    public float touchDistance = 3.0f;
    public LayerMask obstacleMask;

    [Header("감각 설정 - 청각 (Hearing / 달리기 감지)")]
    public float runSpeedThreshold = 3.5f;
    public float runHearingDistance = 10f;
    public bool hearingBlockedByWalls = false;

    [Header("자막 연동")]
    public MainSubtitleController subtitleController;

    [Header("잡힘 페이드 & 재시작")]
    [SerializeField] private CanvasGroup fadeGroup; 
    [SerializeField] private float fadeDuration = 1.0f;
    [SerializeField] private float restartDelay = 0.2f;

    private NavMeshAgent agent;
    private Animator anim;
    private CharacterController playerController;
    private int currentWaypointIndex = 0;
    private float waitTimer = 0f;
    private float loseSightTimer = 0f;

    private static bool isCaughtGlobal = false;

    void Awake()
    {
        isCaughtGlobal = false; 
    }

    void Start()
    {
        agent = GetComponent<NavMeshAgent>();
        anim = GetComponentInChildren<Animator>();

        if (player == null)
        {
            GameObject p = GameObject.FindGameObjectWithTag("Player");
            if (p != null) player = p.transform;
        }

        if (player != null)
            playerController = player.GetComponent<CharacterController>();

        if (subtitleController == null)
            subtitleController = FindFirstObjectByType<MainSubtitleController>();

        if (fadeGroup != null)
        {
            fadeGroup.alpha = 0f;
            fadeGroup.gameObject.SetActive(false);
        }

        agent.speed = patrolSpeed;
        if (waypoints.Length > 0)
            agent.SetDestination(waypoints[0].position);
    }

    void Update()
    {
        if (isCaughtGlobal || player == null) return;

        bool canDetectPlayer = CanDetectPlayer();

        switch (currentState)
        {
            case State.Patrol:
                PatrolUpdate(canDetectPlayer);
                break;

            case State.Chase:
                ChaseUpdate(canDetectPlayer);
                break;
        }

        if (anim != null)
        {
            anim.SetFloat("Speed", agent.velocity.magnitude);
            anim.SetFloat("MotionSpeed", 1f);
            anim.SetBool("Grounded", true);
        }
    }

    void PatrolUpdate(bool detected)
    {
        if (detected)
        {
            currentState = State.Chase;
            agent.speed = chaseSpeed;
            loseSightTimer = 0f;

            if (subtitleController != null)
                subtitleController.ShowGuardDetected();

            return;
        }

        if (waypoints.Length == 0) return;

        if (!agent.pathPending && agent.remainingDistance <= 0.5f)
        {
            waitTimer += Time.deltaTime;
            if (waitTimer >= waitTime)
            {
                currentWaypointIndex = (currentWaypointIndex + 1) % waypoints.Length;
                agent.SetDestination(waypoints[currentWaypointIndex].position);
                waitTimer = 0f;
            }
        }
    }

    void ChaseUpdate(bool detected)
    {
        float distToPlayer = Vector3.Distance(transform.position, player.position);

        if (distToPlayer <= catchDistance)
        {
            TriggerCaughtFreeze();
            return;
        }

        if (detected)
        {
            loseSightTimer = 0f;
            agent.SetDestination(player.position);
        }
        else
        {
            if (!agent.pathPending && agent.remainingDistance <= 1.0f)
            {
                loseSightTimer += Time.deltaTime;
                if (loseSightTimer >= loseSightTime)
                {
                    currentState = State.Patrol;
                    agent.speed = patrolSpeed;
                    if (waypoints.Length > 0)
                        agent.SetDestination(waypoints[currentWaypointIndex].position);
                }
            }
        }
    }

    private void TriggerCaughtFreeze()
    {
        if (isCaughtGlobal) return;
        isCaughtGlobal = true;

        FreezeAllGuards();
        FreezePlayer();
        StartCoroutine(FadeAndRestart());
    }

   private void FreezeAllGuards()
    {
        GuardAI[] guards = FindObjectsByType<GuardAI>(FindObjectsSortMode.None);
        foreach (GuardAI guard in guards)
        {
            if (guard == null) continue;

            if (guard.agent != null && guard.agent.enabled)
            {
                guard.agent.isStopped = true;
                guard.agent.ResetPath();
                guard.agent.velocity = Vector3.zero;
            }

            if (guard.anim != null)
            {
                if (guard.anim.runtimeAnimatorController != null)
                {
                    guard.anim.SetFloat("Speed", 0f);
                    guard.anim.SetFloat("MotionSpeed", 0f);
                }
                guard.anim.speed = 0f; 
            }
        }
    }

    private void FreezePlayer()
    {
        if (player == null) return;

        Transform root = player.root != null ? player.root : player;

        Behaviour[] behaviours = root.GetComponentsInChildren<Behaviour>(true);
        foreach (Behaviour b in behaviours)
        {
            if (b == null) continue;
            string typeName = b.GetType().Name;
            if (typeName == "ThirdPersonController" || typeName == "PlayerInput" || typeName == "StarterAssetsInputs")
                b.enabled = false;
        }

        Animator playerAnim = root.GetComponentInChildren<Animator>(true);
        if (playerAnim != null)
        {
            if (playerAnim.runtimeAnimatorController != null)
            {
                playerAnim.SetFloat("Speed", 0f);
                playerAnim.SetFloat("MotionSpeed", 0f);
            }
            playerAnim.speed = 0f;
        }

        CharacterController[] controllers = root.GetComponentsInChildren<CharacterController>(true);
        foreach (CharacterController cc in controllers)
        {
            if (cc != null) cc.enabled = false;
        }

        Rigidbody[] bodies = root.GetComponentsInChildren<Rigidbody>(true);
        foreach (Rigidbody rb in bodies)
        {
            if (rb == null) continue;
            rb.linearVelocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;
            rb.isKinematic = true;
        }
    }
    private IEnumerator FadeAndRestart()
    {
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        if (fadeGroup != null)
        {
            fadeGroup.gameObject.SetActive(true);
            float t = 0f;
            while (t < fadeDuration)
            {
                t += Time.unscaledDeltaTime;
                fadeGroup.alpha = Mathf.Clamp01(t / fadeDuration);
                yield return null;
            }
            fadeGroup.alpha = 1f;
        }

        if (restartDelay > 0f)
            yield return new WaitForSecondsRealtime(restartDelay);

        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    bool CanDetectPlayer()
    {
        Vector3 eyePos = transform.position + Vector3.up * 1.2f;
        Vector3 targetPos = player.position + Vector3.up * 0.8f;
        Vector3 dirToPlayer = (targetPos - eyePos).normalized;
        float distToPlayer = Vector3.Distance(eyePos, targetPos);

        if (distToPlayer <= touchDistance)
        {
            if (!Physics.Raycast(eyePos, dirToPlayer, distToPlayer, obstacleMask))
                return true;
        }

        if (IsPlayerRunning() && distToPlayer <= runHearingDistance)
        {
            if (!hearingBlockedByWalls || !Physics.Raycast(eyePos, dirToPlayer, distToPlayer, obstacleMask))
                return true;
        }

        if (distToPlayer <= viewDistance)
        {
            float angle = Vector3.Angle(transform.forward, dirToPlayer);
            if (angle <= viewAngle * 0.5f)
            {
                if (!Physics.Raycast(eyePos, dirToPlayer, distToPlayer, obstacleMask))
                    return true;
            }
        }

        return false;
    }

    bool IsPlayerRunning()
    {
        if (playerController == null) return false;
        Vector3 horizontalVelocity = new Vector3(playerController.velocity.x, 0f, playerController.velocity.z);
        return horizontalVelocity.magnitude >= runSpeedThreshold;
    }

    private void OnFootstep(AnimationEvent animationEvent) { }
    private void OnLand(AnimationEvent animationEvent) { }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, viewDistance);

        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, touchDistance);

        Gizmos.color = new Color(1f, 0.5f, 0f);
        Gizmos.DrawWireSphere(transform.position, runHearingDistance);

        Vector3 leftBoundary = Quaternion.Euler(0, -viewAngle * 0.5f, 0) * transform.forward;
        Vector3 rightBoundary = Quaternion.Euler(0, viewAngle * 0.5f, 0) * transform.forward;

        Gizmos.color = Color.cyan;
        Gizmos.DrawRay(transform.position + Vector3.up, leftBoundary * viewDistance);
        Gizmos.DrawRay(transform.position + Vector3.up, rightBoundary * viewDistance);
    }
}