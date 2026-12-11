using UnityEngine;

public class Damage : MonoBehaviour
{
    [SerializeField] private float damage = 5f;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            AllReferenceScript.Instance.playerDamage.DamageToPlayer(damage);
        }
    }
}
