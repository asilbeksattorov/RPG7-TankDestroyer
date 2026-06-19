using UnityEngine;
using System.Collections.Generic;

public class TankSpawner : MonoBehaviour
{
    [Header("Tank Prefab")]
    public GameObject tankPrefab;

    [Header("Spawn nuqtalari (Inspector'da qo'shing)")]
    public Transform[] spawnPoints;

    private List<GameObject> activeTanks = new List<GameObject>();

    public void SpawnTanks(int count)
    {
        // Oldingi tanklarni tozalaymiz
        foreach (GameObject t in activeTanks)
            if (t != null) Destroy(t);
        activeTanks.Clear();

        for (int i = 0; i < count; i++)
        {
            Transform spawnPoint = spawnPoints[i % spawnPoints.Length];
            GameObject tank = Instantiate(tankPrefab, spawnPoint.position, spawnPoint.rotation);
            activeTanks.Add(tank);
        }
    }
}
