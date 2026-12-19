using System;
using UnityEngine;

public class PlayerDamage : MonoBehaviour, IDamagable
{
    [SerializeField] private Rigidbody rb;
    [SerializeField] private float appliedForce = 15f;
    [SerializeField] private float damageAngle = 30f;
    [SerializeField] private float damageCooldownTime = 0.5f;
    [SerializeField] private float damageTimer = 0f;

    public event EventHandler onTakenDamage;

    private void Update()
    {
        if (AllReferenceScript.Instance.player.GetIsDamaging())
        {
            damageTimer += Time.deltaTime;

            if (damageTimer > damageCooldownTime)
            {
                AllReferenceScript.Instance.player.SetIsDamaging(false);
                damageTimer = 0f;
            }

        }
    }


    public void TakeDamage(float damage)
    {
        //damage logic Here.
        AllReferenceScript.Instance.player.SetIsDamaging(true);
        MovePlayerBackAfterDamage();
    }

    private void MovePlayerBackAfterDamage()
    {
        rb.linearVelocity = Vector3.zero;

        float angle = damageAngle * Mathf.Deg2Rad;

        Vector3 knockbackDirection = -transform.right;
        Vector3 gravityDirectionVector = transform.up;

        Vector3 direction = (knockbackDirection * Mathf.Cos(angle) + gravityDirectionVector * Mathf.Sin(angle)).normalized;

        rb.AddForce(direction * appliedForce, ForceMode.Impulse);

        Debug.DrawRay(transform.position, knockbackDirection * 2f, Color.red);
        Debug.DrawRay(transform.position, gravityDirectionVector * 2f, Color.green);
        Debug.DrawRay(transform.position, direction.normalized * appliedForce, Color.yellow);
    }

}
