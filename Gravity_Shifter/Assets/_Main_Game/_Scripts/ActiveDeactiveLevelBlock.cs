using UnityEngine;

public class ActiveDeactiveLevelBlock : MonoBehaviour
{
    [SerializeField] private string triggeringTag = "Trigger";
    [SerializeField] private bool isForActivateBlock = false; 

    private void OnTriggerEnter(Collider other)
    {
        if (other.transform.tag == triggeringTag)
        {
            if (isForActivateBlock)
            {
                AllReferenceScript.Instance.levelGenerator.SpawnLevelBlocks();
            }
            else
            {
                AllReferenceScript.Instance.levelGenerator.DespawnLevelBlocks();
            }
        }
    }
}
