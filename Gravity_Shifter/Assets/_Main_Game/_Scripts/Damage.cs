using UnityEngine;

public class Damage : MonoBehaviour
{
    [SerializeField] private float damage = 5f;

    private void OnTriggerEnter(Collider other)
    {
        //if (other.CompareTag("Player"))
        //{
        //    AllReferenceScript.Instance.playerDamage.DamageToPlayer(damage);
        //}

        IDamagable damagable = other.transform.GetComponent<IDamagable>();
        if (damagable == null)
        {
            Debug.Log("IDamagable is Missing from Damage Script");
            return;
        }
        damagable.TakeDamage(damage);

    }
}
