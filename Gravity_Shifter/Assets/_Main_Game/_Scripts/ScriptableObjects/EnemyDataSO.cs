using UnityEngine;

[CreateAssetMenu()]
public class EnemyDataSO : ScriptableObject
{
    [SerializeField] private float maxHealth = 100f;

    [SerializeField] private float damage = 20f;

    [SerializeField] private float detectionRange = 5f;

    [SerializeField] private float attackRange = 1.5f;

    [SerializeField] private float patrolSpeed = 2f;

    [SerializeField] private float chaseSpeed = 4f;

    [SerializeField] private float attackCooldown = 1f;

    public float Maxhealth => maxHealth;
    public float Damage => damage;
    public float DetectionRange => detectionRange;
    public float AttackRange => attackRange;
    public float PatrolSpeed => patrolSpeed;
    public float ChaseSpeed => chaseSpeed;
    public float AttackCooldown => attackCooldown;

}