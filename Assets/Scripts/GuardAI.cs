using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;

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
    public float touchDistance = 3.0f;      // 걸을 때/서 있을 때의 기본 근접 감지 거리
    public LayerMask obstacleMask;

    [Header("감각 설정 - 청각 (Hearing / 달리기 감지)")]
    public float runSpeedThreshold = 3.5f;  // 이 속도 이상이면 '달리기'로 판정 (StarterAssets 걷기 2.0 / 달리기 5.3)
    public float runHearingDistance = 10f;  // 달릴 때 발소리를 듣는 범위 (360도 전방향)
    public bool hearingBlockedByWalls = false; // true면 벽 너머 발소리는 못 들음, false면 벽 너머도 들림

    private NavMeshAgent agent;
    private Animator anim;
    private CharacterController playerController;
    private int currentWaypointIndex = 0;
    private float waitTimer = 0f;
    private float loseSightTimer = 0f;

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
        {
            playerController = player.GetComponent<CharacterController>();
        }

        agent.speed = patrolSpeed;
        if (waypoints.Length > 0)
        {
            agent.SetDestination(waypoints[0].position);
        }
    }

    void Update()
    {
        if (player == null) return;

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
            Debug.Log("경비원에게 잡혔습니다! 씬을 재시작합니다.");
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
            return;
        }

        if (detected)
        {
            loseSightTimer = 0f;
            agent.SetDestination(player.position);
        }
        else
        {
            // 시야에서 놓쳐도 마지막으로 본/들은 위치까지 이동한 뒤 포기 타이머 시작
            if (!agent.pathPending && agent.remainingDistance <= 1.0f)
            {
                loseSightTimer += Time.deltaTime;
                if (loseSightTimer >= loseSightTime)
                {
                    currentState = State.Patrol;
                    agent.speed = patrolSpeed;
                    if (waypoints.Length > 0)
                    {
                        agent.SetDestination(waypoints[currentWaypointIndex].position);
                    }
                }
            }
        }
    }

    bool CanDetectPlayer()
    {
        Vector3 eyePos = transform.position + Vector3.up * 1.2f;
        Vector3 targetPos = player.position + Vector3.up * 0.8f;
        Vector3 dirToPlayer = (targetPos - eyePos).normalized;
        float distToPlayer = Vector3.Distance(eyePos, targetPos);

        // 1. Touch (근접 감지)
        if (distToPlayer <= touchDistance)
        {
            if (!Physics.Raycast(eyePos, dirToPlayer, distToPlayer, obstacleMask))
                return true;
        }

        // 2. Hearing (청각: 플레이어가 달리는 중이면 넓은 360도 범위로 감지)
        if (IsPlayerRunning() && distToPlayer <= runHearingDistance)
        {
            if (!hearingBlockedByWalls || !Physics.Raycast(eyePos, dirToPlayer, distToPlayer, obstacleMask))
                return true;
        }

        // 3. Sight (시야 감지)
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
        // 수평(X, Z) 이동 속도만 계산 (점프/낙하 속도 제외)
        Vector3 horizontalVelocity = new Vector3(playerController.velocity.x, 0f, playerController.velocity.z);
        return horizontalVelocity.magnitude >= runSpeedThreshold;
    }

    // StarterAssets 애니메이션 이벤트 에러 방지
    private void OnFootstep(AnimationEvent animationEvent) { }
    private void OnLand(AnimationEvent animationEvent) { }

    // Scene 뷰에서 시야(노랑/하늘), 근접(빨강), 달리기 청각(주황) 범위 시각화
    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, viewDistance);

        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, touchDistance);

        Gizmos.color = new Color(1f, 0.5f, 0f); // 주황색: 달리기 발소리 감지 범위
        Gizmos.DrawWireSphere(transform.position, runHearingDistance);

        Vector3 leftBoundary = Quaternion.Euler(0, -viewAngle * 0.5f, 0) * transform.forward;
        Vector3 rightBoundary = Quaternion.Euler(0, viewAngle * 0.5f, 0) * transform.forward;

        Gizmos.color = Color.cyan;
        Gizmos.DrawRay(transform.position + Vector3.up, leftBoundary * viewDistance);
        Gizmos.DrawRay(transform.position + Vector3.up, rightBoundary * viewDistance);
    }
}