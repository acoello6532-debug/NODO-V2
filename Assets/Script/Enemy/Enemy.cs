using UnityEngine;
using UnityEngine.Serialization;

public class Enemy : MonoBehaviour
{
    public enum State { Patrol, Chase, Return }
    public enum AbandonCondition { A_DistanceToCharacter, B_DistanceToSegment, C_DistanceToLastPatrolPoint }

    [Header("Ruta")]
    [SerializeField, FormerlySerializedAs("pointA")] private Transform posA;
    [SerializeField, FormerlySerializedAs("pointB")] private Transform posB;

    [Header("Objetivo")]
    [SerializeField, FormerlySerializedAs("character")] private Transform targetCharacter;

    [Header("Movimiento")]
    [SerializeField] private float speed = 3f;
    [SerializeField] private float chaseSpeed = 3.5f;
    [SerializeField] private float minDistnce = 1.5f;
    [SerializeField] private float rotationSpeed = 8f;

    [Header("Deteccion")]
    [SerializeField] private float viewAngle = 90f;
    [SerializeField] private float detectionDistance = 8f;

    [Header("Abandono")]
    [SerializeField] private AbandonCondition abandonCondition = AbandonCondition.B_DistanceToSegment;
    [SerializeField] private float abandonDistance = 10f;

    [Header("Animacion")]
    [SerializeField] private Animator animator;

    [Header("Estado (solo lectura)")]
    [SerializeField] private State state = State.Patrol;

    private Vector3 target;
    private Vector3 lastPatrolPosition;
    private Vector3 returnPoint;

    public State CurrentState => state;

    private void Start()
    {
        if (posB != null) target = posB.position;
    }

    private void Update()
    {
        Vector3 previous = transform.position;

        switch (state)
        {
            case State.Patrol:
                PingPong();
                if (Looking())
                {
                    lastPatrolPosition = transform.position;
                    state = State.Chase;
                }
                break;

            case State.Chase:
                Follower();
                if (ShouldAbandon())
                {
                    returnPoint = GetReturnPoint();
                    state = State.Return;
                }
                break;

            case State.Return:
                if (MoveTo(returnPoint, speed))
                {
                    target = posA.position;
                    state = State.Patrol;
                }
                break;
        }

        UpdateAnimator((transform.position - previous).sqrMagnitude > 0f);
    }

    // Envia los parametros al Animator (Monster.controller).
    private void UpdateAnimator(bool isMoving)
    {
        if (animator == null) return;
        animator.SetBool("isWalking", isMoving);
        animator.SetBool("isRunning", isMoving && state == State.Chase);
    }

    // Patrulla entre A y B.
    private void PingPong()
    {
        if (posA == null || posB == null) return;

        MoveTo(target, speed);

        Vector3 goals = target - transform.position;
        goals.y = 0f;
        if (goals.sqrMagnitude < 0.001f)
        {
            target = (target == posB.position) ? posA.position : posB.position;
        }
    }

    // Persigue al personaje hasta la distancia minima.
    private void Follower()
    {
        if (targetCharacter == null) return;

        Vector3 direction = targetCharacter.position - transform.position;
        direction.y = 0f;

        if (direction.sqrMagnitude > minDistnce * minDistnce)
        {
            Vector3 goal = new Vector3(targetCharacter.position.x, transform.position.y, targetCharacter.position.z);
            transform.position = Vector3.MoveTowards(transform.position, goal, chaseSpeed * Time.deltaTime);
        }

        Face(direction);
    }

    // Deteccion con producto punto.
    private bool Looking()
    {
        if (targetCharacter == null) return false;

        Vector3 toCharacter = targetCharacter.position - transform.position;
        toCharacter.y = 0f;

        float sqrDistance = toCharacter.sqrMagnitude;
        if (sqrDistance < 0.0001f) return true;
        if (sqrDistance > detectionDistance * detectionDistance) return false;

        Vector3 dirToCharacter = toCharacter.normalized;
        Vector3 forward = transform.forward;
        forward.y = 0f;
        forward.Normalize();

        float dot = Vector3.Dot(forward, dirToCharacter);
        float threshold = Mathf.Cos(viewAngle * 0.5f * Mathf.Deg2Rad);
        return dot >= threshold;
    }

    private bool ShouldAbandon()
    {
        float x2 = abandonDistance * abandonDistance;
        switch (abandonCondition)
        {
            case AbandonCondition.A_DistanceToCharacter:
                return targetCharacter == null || (targetCharacter.position - transform.position).sqrMagnitude > x2;
            case AbandonCondition.C_DistanceToLastPatrolPoint:
                return (lastPatrolPosition - transform.position).sqrMagnitude > x2;
            default:
                return (ClosestPointOnSegment(transform.position) - transform.position).sqrMagnitude > x2;
        }
    }

    private Vector3 GetReturnPoint()
    {
        if (abandonCondition == AbandonCondition.C_DistanceToLastPatrolPoint) return lastPatrolPosition;
        return ClosestPointOnSegment(transform.position);
    }

    // Punto mas cercano del segmento A-B.
    private Vector3 ClosestPointOnSegment(Vector3 p)
    {
        Vector3 a = posA.position;
        Vector3 b = posB.position;
        Vector3 ab = b - a;
        float t = Mathf.Clamp01(Vector3.Dot(p - a, ab) / ab.sqrMagnitude);
        Vector3 closest = a + ab * t;
        closest.y = transform.position.y;
        return closest;
    }

    private bool MoveTo(Vector3 destination, float moveSpeed)
    {
        destination.y = transform.position.y;
        Vector3 dir = destination - transform.position;
        transform.position = Vector3.MoveTowards(transform.position, destination, moveSpeed * Time.deltaTime);
        Face(dir);
        return (destination - transform.position).sqrMagnitude < 0.001f;
    }

    private void Face(Vector3 dir)
    {
        dir.y = 0f;
        if (dir.sqrMagnitude < 0.0001f) return;
        Quaternion look = Quaternion.LookRotation(dir);
        transform.rotation = Quaternion.Slerp(transform.rotation, look, rotationSpeed * Time.deltaTime);
    }
}
