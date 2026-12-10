using UnityEngine;

public class SpikeTrigger : MonoBehaviour
{
    [SerializeField] private Animation anim;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            anim.Play();
        }
    }
}
