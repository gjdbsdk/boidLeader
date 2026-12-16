using UnityEngine;

public class RobotSardineSwimCircle : MonoBehaviour
{
    [Header("Cylinder Bounds (FishTank Scale 0.2, 0.1, 0.2)")]
    public Transform cylinderCenter;
    [Tooltip("로컬 기준 원통 반지름(0.5가 벽면). 0.28~0.38 권장")]
    public float orbitRadius = 0.34f;
    public float verticalOffset = 0.0f;
    public float maxVerticalDeviation = 0.15f;
    public bool useLocalSpace = true;

    [Header("Circular Swim (원형 경로)")]
    [Tooltip("한 바퀴 도는 속도(라디안/초 기준 권장 0.8 ~ 1.6)")]
    public float angularSpeed = 1.1f;
    [Tooltip("0보다 크면 각도를 이 간격(초)으로 뚝뚝 끊어서 진행합니다.")]
    public float stepInterval = 0.07f;
    [Tooltip("1: 반시계/시계 방향, -1: 반대 방향")]
    public int swimDirection = 1;

    [Header("Mechanical / Jerky Motion (로봇 삐걱거림)")]
    [Tooltip("각도 스냅 단위(0이면 부드럽게, 8~15면 살짝 뚝뚝 끊김)")]
    public float angleSnapStep = 10f;
    [Tooltip("헤엄칠 때 좌우 롤(삐걱) 진폭(도)")]
    public float jitterRollAngle = 6f;
    [Tooltip("헤엄칠 때 상하 피치(끄덕/삐걱) 진폭(도)")]
    public float jitterPitchAngle = 3f;
    public float jitterFrequency = 20f;
    [Tooltip("가끔 모터가 걸린 것처럼 살짝 멈칫하는 확률")]
    public float stutterChance = 0.06f;
    public float stutterDuration = 0.05f;

    private float _angleRad;
    private float _stepTimer;
    private float _stutterTimer;
    private float _jitterPhase;

    void Start()
    {
        if (cylinderCenter == null)
        {
            cylinderCenter = transform.parent != null ? transform.parent : transform;
        }

        // 현재 위치 기준 초기 각도 계산
        Vector3 localPos = GetLocalPos(transform.position);
        _angleRad = Mathf.Atan2(localPos.z, localPos.x);
        if (new Vector2(localPos.x, localPos.z).magnitude < 0.01f)
        {
            _angleRad = 0f;
        }
    }

    void Update()
    {
        float dt = Time.deltaTime;
        float dirSign = swimDirection >= 0 ? 1f : -1f;

        if (_stutterTimer > 0f)
        {
            _stutterTimer -= dt;
            ApplyPose(dt, dirSign, isMoving: false);
            return;
        }

        if (stutterChance > 0f && Random.value < stutterChance * dt * 10f)
        {
            _stutterTimer = stutterDuration;
            ApplyPose(dt, dirSign, isMoving: false);
            return;
        }

        bool movedThisFrame = false;
        if (stepInterval > 0f)
        {
            _stepTimer += dt;
            if (_stepTimer >= stepInterval)
            {
                _angleRad += angularSpeed * dirSign * _stepTimer;
                _stepTimer = 0f;
                movedThisFrame = true;
            }
        }
        else
        {
            _angleRad += angularSpeed * dirSign * dt;
            movedThisFrame = true;
        }

        ApplyPose(dt, dirSign, movedThisFrame);
    }

    void ApplyPose(float dt, float dirSign, bool isMoving)
    {
        float r = Mathf.Clamp(orbitRadius, 0.02f, 0.45f);
        float angleToUse = _angleRad;

        if (angleSnapStep > 0f)
        {
            float deg = angleToUse * Mathf.Rad2Deg;
            deg = Mathf.Round(deg / angleSnapStep) * angleSnapStep;
            angleToUse = deg * Mathf.Deg2Rad;
        }

        // 원형 경로 상의 로컬 좌표
        float lx = Mathf.Cos(angleToUse) * r;
        float lz = Mathf.Sin(angleToUse) * r;

        // 접선 방향(헤엄치는 진행 방향) 계산
        // (cos t, sin t) 미분 -> (-sin t, cos t)
        Vector3 tangentLocal = new Vector3(-Mathf.Sin(angleToUse), 0f, Mathf.Cos(angleToUse)) * dirSign;

        _jitterPhase += dt * jitterFrequency * (isMoving ? 1.5f : 0.5f);

        // 아주 미세한 상하 떨림(원통 높이 제한 내)
        float maxY = Mathf.Max(0f, maxVerticalDeviation);
        float ly = Mathf.Clamp(
            verticalOffset + Mathf.Sin(_jitterPhase * 1.4f) * (maxY * 0.35f),
            verticalOffset - maxY,
            verticalOffset + maxY
        );

        Vector3 targetWorldPos = ToWorldPos(new Vector3(lx, ly, lz));
        transform.position = targetWorldPos;

        // 진행 방향(접선)을 바라보게 회전 + 삐걱거리는 롤/피치 적용
        Vector3 worldForward = GetWorldDirection(tangentLocal);
        if (worldForward.sqrMagnitude > 0.0001f)
        {
            Quaternion baseLook = Quaternion.LookRotation(worldForward.normalized, Vector3.up);

            float rawRoll = Mathf.Sin(_jitterPhase * 2.2f) * jitterRollAngle;
            float rawPitch = Mathf.Cos(_jitterPhase * 1.6f) * jitterPitchAngle;

            // 삐걱거림도 살짝 불연속적으로 끊어지게
            float snappedRoll = Mathf.Round(rawRoll / 1.5f) * 1.5f;
            float snappedPitch = Mathf.Round(rawPitch / 1.0f) * 1.0f;

            transform.rotation = baseLook * Quaternion.Euler(snappedPitch, 0f, snappedRoll);
        }
    }

    Vector3 GetLocalPos(Vector3 worldPos)
    {
        if (useLocalSpace && cylinderCenter != null)
            return cylinderCenter.InverseTransformPoint(worldPos);
        Vector3 c = cylinderCenter != null ? cylinderCenter.position : Vector3.zero;
        return worldPos - c;
    }

    Vector3 ToWorldPos(Vector3 localPos)
    {
        if (useLocalSpace && cylinderCenter != null)
            return cylinderCenter.TransformPoint(localPos);
        Vector3 c = cylinderCenter != null ? cylinderCenter.position : Vector3.zero;
        return c + localPos;
    }

    Vector3 GetWorldDirection(Vector3 localDir)
    {
        if (useLocalSpace && cylinderCenter != null)
            return cylinderCenter.TransformDirection(localDir);
        return localDir;
    }

    void OnDrawGizmosSelected()
    {
        Transform centerTr = cylinderCenter != null ? cylinderCenter : (transform.parent != null ? transform.parent : transform);
        if (centerTr == null) return;

        float r = Mathf.Clamp(orbitRadius, 0.02f, 0.45f);
        Matrix4x4 prev = Gizmos.matrix;
        if (useLocalSpace) Gizmos.matrix = centerTr.localToWorldMatrix;

        Vector3 c = useLocalSpace ? new Vector3(0f, verticalOffset, 0f) : centerTr.position + new Vector3(0f, verticalOffset, 0f);
        Gizmos.color = Color.cyan;
        Vector3 prevPt = c + new Vector3(r, 0f, 0f);
        for (int i = 1; i <= 32; i++)
        {
            float a = (Mathf.PI * 2f * i) / 32f;
            Vector3 nextPt = c + new Vector3(Mathf.Cos(a) * r, 0f, Mathf.Sin(a) * r);
            Gizmos.DrawLine(prevPt, nextPt);
            prevPt = nextPt;
        }
        Gizmos.matrix = prev;
    }
}