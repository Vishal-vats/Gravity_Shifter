using UnityEngine;
using System.Collections.Generic;

public class RandomAssigner : MonoBehaviour
{
    [SerializeField] private List<Transform> levelBlockRandomPositionPointList;
    [SerializeField] private List<Transform> toBeRandomizeObject;

    private void OnEnable()
    {
        for (int i = levelBlockRandomPositionPointList.Count - 1; i > 0; i--)
        {
            int randomIndex = Random.Range(0, i + 1);

            Transform temp = levelBlockRandomPositionPointList[i];
            levelBlockRandomPositionPointList[i] = levelBlockRandomPositionPointList[randomIndex];
            levelBlockRandomPositionPointList[randomIndex] = temp;
        }

        for (int i = 0; i < levelBlockRandomPositionPointList.Count; i++)
        {
            toBeRandomizeObject[i].parent = null;
            toBeRandomizeObject[i].parent = levelBlockRandomPositionPointList[i];
            toBeRandomizeObject[i].localPosition = Vector3.zero;
        }


    }

}
