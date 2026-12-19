using UnityEngine;

public class EnemyBase : MonoBehaviour
{
    [SerializeField] protected Transform player;
    [SerializeField] protected Rigidbody rb;
    [SerializeField] protected Transform eyeballPoint;
    [SerializeField] protected Transform footPoint;
    [SerializeField] protected LayerMask obstacleLayerMask;
    [SerializeField] protected float lineOfSightLength = 10f;

    protected EnemyStateMachine enemyStateMachine;

    private bool degubTransition = true;

    protected EnemyDataSO enemyDataSO;

    public Transform Player => player;
    public bool HasPlayer => player != null;

    protected virtual void Awake()
    {
        if (rb == null)
        {
            rb = GetComponent<Rigidbody>();
        }

        if (rb == null)
        {
            Debug.Log("RigidBody is Missing");
            return;
        }

        enemyStateMachine = new EnemyStateMachine(this, degubTransition);
    }

    protected virtual void Update()
    {
        enemyStateMachine.Update();
    }

    protected virtual void FixedUpdate()
    {
        enemyStateMachine.FixedUpdate();
    }

    public void ChangeState(IEnemyState state)
    {
        enemyStateMachine.ChangeState(state);
    }

    public bool IsPlayerInRange(float detectionRange)
    {
        Vector3 difference = new Vector3(player.position.x - transform.position.x, player.position.y - transform.position.y, 0f);
        return difference.sqrMagnitude <= detectionRange * detectionRange;
    }

    public bool IsPathClear(Vector3 origin, Vector3 target)
    {
        Vector3 direction = target - origin;
        direction.z = 0f;
        direction.Normalize();

        Debug.DrawRay(origin, direction,Color.blue);

        if (Physics.Raycast(origin, direction, out RaycastHit hitInfo, lineOfSightLength, obstacleLayerMask))
        {
            return hitInfo.transform == player;
        }

        return false;
    }

    public bool HasLineOfSight()
    {
        if (player == null)
        {
            Debug.Log("Player is Missing");
            return false;
        }

        bool eyeSightClear = IsPathClear(eyeballPoint.position, player.position);
        bool footSightClear = IsPathClear(footPoint.position, player.position);

        return eyeSightClear || footSightClear;

    }

    public bool CanSeePlayer(float detectionRange)
    {
        return IsPlayerInRange(detectionRange) && HasLineOfSight();
    }
}
