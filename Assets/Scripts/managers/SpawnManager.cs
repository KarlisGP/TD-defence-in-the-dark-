using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class WaveManager : MonoBehaviour
{
    [System.Serializable]
    public class EnemyGroup
    {
        public GameObject enemyPrefab;
        public int count;
        public float spawnRate = 1f;
    }

    [System.Serializable]
    public class Wave
    {
        public string waveName;
        public List<EnemyGroup> enemyGroups;
        public float delayAfterWave = 5f;
    }

    [Header("Global Settings")]
    public float initialStartDelay = 3f; // Set this to 3 in the Inspector
    public List<Wave> waves;
    public Transform spawnPoint;
    
    private int currentWaveIndex = 0;

    void Start()
    {
        StartCoroutine(MasterWaveRoutine());
    }

    IEnumerator MasterWaveRoutine()
    {
        // --- ADDED THIS LINE FOR THE START DELAY ---
        Debug.Log("Waiting for " + initialStartDelay + " seconds before first wave...");
        yield return new WaitForSeconds(initialStartDelay);

        while (currentWaveIndex < waves.Count)
        {
            Wave currentWave = waves[currentWaveIndex];
            Debug.Log("Starting " + currentWave.waveName);

            foreach (EnemyGroup group in currentWave.enemyGroups)
            {
                if (group.enemyPrefab == null) continue;

                for (int i = 0; i < group.count; i++)
                {
                    Instantiate(group.enemyPrefab, spawnPoint.position, Quaternion.identity);
                    yield return new WaitForSeconds(group.spawnRate);
                }
            }

            currentWaveIndex++;

            // Wait the specified time before allowing the next wave to start
            yield return new WaitForSeconds(currentWave.delayAfterWave);
        }
        
        // Let the GameManager know we are finished spawning everything
        if(GameManager.instance != null) GameManager.instance.NotifyAllWavesSpawned();
        Debug.Log("All waves complete!");
    }
}