using UnityEngine;
using System.Collections.Generic;

public class LevelGenerator : MonoBehaviour
{
    [SerializeField] private LevelsPrefabsSO levelData;

    [SerializeField] private List<Transform> ActiveLevelBlocks = new List<Transform>();
    [SerializeField] private List<Transform> DeactiveLevelBlocks = new List<Transform>();

    [SerializeField] private Transform levelBlockStartPoint;
    [SerializeField] private int maxActiveBlockCount = 5;
    [SerializeField] private float levelBlockPositoinMultiplier = 135f;
    [SerializeField] private float cumilativeLevelBlockLength = 0f;

    private void Start()
    {
        InitializeLevelBlocks();
    }

    private void InitializeLevelBlocks()
    {
        for (int i = 0; i < levelData.levelsPrefabs.Count; i++)
        {
            Transform go = Instantiate(levelData.levelsPrefabs[i].prefab);
            go.gameObject.SetActive(false);
            DeactiveLevelBlocks.Add(go);
        }

        for (int i = 1; i <= maxActiveBlockCount; i++)
        {
            DeactiveLevelBlocks[0].position = new Vector3(1, 0, 0) * ((i - 1) * levelBlockPositoinMultiplier);
            cumilativeLevelBlockLength += levelBlockPositoinMultiplier;
            ActiveLevelBlocks.Add(DeactiveLevelBlocks[0]);
            DeactiveLevelBlocks.Remove(DeactiveLevelBlocks[0]);
            ActiveLevelBlocks[i - 1].gameObject.SetActive(true);
        }

    }


    public void SpawnLevelBlocks()
    {
        if (ActiveLevelBlocks.Count >= maxActiveBlockCount)
        {
            return;
        }

        int i = Random.Range(0,DeactiveLevelBlocks.Count);
        DeactiveLevelBlocks[i].gameObject.SetActive(true);
        DeactiveLevelBlocks[i].position = new Vector3(1, 0, 0) * cumilativeLevelBlockLength;

        cumilativeLevelBlockLength += levelBlockPositoinMultiplier;

        ActiveLevelBlocks.Add(DeactiveLevelBlocks[i]);
        DeactiveLevelBlocks.Remove(DeactiveLevelBlocks[i]);


    }

    public void DespawnLevelBlocks()
    {
        ActiveLevelBlocks[0].gameObject.SetActive(false);
        DeactiveLevelBlocks.Add(ActiveLevelBlocks[0]);
        ActiveLevelBlocks.Remove(ActiveLevelBlocks[0]);
    }
}
