using UnityEngine;
using UnityEngine.Timeline;

public class SpiderEnemy : EnemyBase
{
    [SerializeField] private Transform patrolPointA;
    [SerializeField] private Transform patrolPointB;

    [SerializeField] private Animator animator;

    [SerializeField] private float rotateDuration = 0.5f;
    private float rotateTimer;

    [SerializeField] private float reachingDistance = 0.1f;

    private Transform currentPatrolTarget;

    public Transform CurrentPatrolTarget => currentPatrolTarget;


    protected override void Update()
    {
        base.Update();


    }

    public void SwitchPatrolTarget()
    {
        if (currentPatrolTarget == patrolPointA)
        {
            currentPatrolTarget = patrolPointB;
        }
        else
        {
            currentPatrolTarget = patrolPointA;
        }
    }


    public void MoveTowards(Vector3 from, Vector3 to, float speed)
    {
        float difference = from.x - transform.position.x;

        if (Mathf.Abs(difference) <= reachingDistance)
        {
            StopMovement();
            return;
        }

        float direction = Mathf.Sign(difference);

        FaceDirection(direction);

        Vector3 velocity = rb.linearVelocity;

        velocity.x = direction * speed;

        rb.linearVelocity = velocity;
    }

    private void FaceDirection(float direction)
    {
        rotateTimer += Time.deltaTime;

        Quaternion targetRotation = direction > 0 ? Quaternion.Euler(0f, 0f, 0f) : Quaternion.Euler(0f, 180f, 0f);

        float t = rotateTimer / rotateDuration;

        Quaternion rotation = Quaternion.Slerp(transform.localRotation, targetRotation, t);

        transform.localRotation = rotation;

        if (rotateTimer >= rotateDuration)
        {
            rotateTimer = 0f;
            transform.localRotation = targetRotation;
        }
    }

    public void StopMovement()
    {
        if (rb == null)
        {
            Debug.Log("RigidBody is Missing calling From SpiderEnemy");
            return;
        }

        Vector3 vel = rb.linearVelocity;
        vel.x = 0f;
        rb.linearVelocity = vel;
    }

    public void TriggerAnimationName(string name)
    {
        if (animator == null)
        {
            Debug.Log("Animator is Missing from SpiderEnemy");
            return;
        }

        animator.SetTrigger(name);
    }


    public void PerformAttack()
    {
        //Vector3 attackCenter = transform.position + Vector3.right * facingDirection * attackOffset;

        //Collider[] hits = Physics.OverlapSphere(attackCenter, attackRadius, playerLayers, QueryTriggerInteraction.Collide);

        //foreach (Collider hit in hits)
        //{
        //    IDamagable damage = hit.GetComponent<IDamagable>();

        //    if (hit == null)
        //    {
        //        continue;
        //    }

        //    damage.TakeDamage(enemyDataSO.Damage);
        //    break;

        //}

    }



    #region Debugging Visual
    // Visuals For development

    private void OnDrawGizmosSelected()
    {
        // Detection range
        Gizmos.color = Color.yellow;
        DrawCircleXY(transform.position, enemyDataSO.DetectionRange);

        // Attack range
        Gizmos.color = Color.red;
        DrawCircleXY(transform.position, enemyDataSO.AttackRange);

        // Actual attack hit area
        //nt direction = facingDirection;

        // Vector3 attackCenter = transform.position + Vector3.right * direction * attackOffset;

        Gizmos.color = Color.magenta;

        //Gizmos.DrawWireSphere(attackCenter, attackRadius);

        // Patrol points
        Gizmos.color = Color.cyan;

        if (patrolPointA != null)
            Gizmos.DrawSphere(patrolPointA.position, 0.12f);

        if (patrolPointB != null)
            Gizmos.DrawSphere(patrolPointB.position, 0.12f);

        if (patrolPointA != null && patrolPointB != null)
            Gizmos.DrawLine(patrolPointA.position, patrolPointB.position);
    }

    private void DrawCircleXY(Vector3 center, float radius)
    {
        const int segments = 40;

        Vector3 previousPoint = center + new Vector3(radius, 0f, 0f);

        for (int i = 1; i <= segments; i++)
        {
            float angle = i * Mathf.PI * 2f / segments;

            Vector3 nextPoint = center + new Vector3(Mathf.Cos(angle) * radius, Mathf.Sin(angle) * radius, 0f);

            Gizmos.DrawLine(previousPoint, nextPoint);

            previousPoint = nextPoint;
        }
    }
    #endregion
}
