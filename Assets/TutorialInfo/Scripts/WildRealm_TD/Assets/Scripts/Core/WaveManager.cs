using UnityEngine;
using System.Collections;
using System.Collections.Generic;

namespace WildRealm
{
    [System.Serializable]
    public class EnemySpawnEntry
    {
        public GameObject enemyPrefab;
        public int count = 5;
        public float spawnInterval = 1.5f;
    }

    [System.Serializable]
    public class Wave
    {
        public string waveName = "Wave 1";
        public List<EnemySpawnEntry> enemies = new List<EnemySpawnEntry>();
        public float delayBetweenGroups = 2f;
    }

    public class WaveManager : MonoBehaviour
    {
        public static WaveManager Instance;

        [Header("Level 1 – Farm (3 Waves)")]
        public List<Wave> waves = new List<Wave>();

        [Header("Spawn")]
        public Transform spawnPoint;
        public Transform[] waypoints;

        [Header("State")]
        public int currentWave = 0;
        public int enemiesAlive = 0;
        public bool levelCompleted = false;

        public delegate void WaveStartedEvent(int waveIndex);
        public static event WaveStartedEvent OnWaveStarted;

        public delegate void WaveCompletedEvent(int waveIndex);
        public static event WaveCompletedEvent OnWaveCompleted;

        public delegate void LevelCompletedEvent();
        public static event LevelCompletedEvent OnLevelCompleted;

        void Awake()
        {
            Instance = this;
        }

        void OnEnable()
        {
            Enemy.OnEnemyDied += HandleEnemyRemoved;
            Enemy.OnEnemyReachedGoal += HandleEnemyRemoved;
        }

        void OnDisable()
        {
            Enemy.OnEnemyDied -= HandleEnemyRemoved;
            Enemy.OnEnemyReachedGoal -= HandleEnemyRemoved;
        }

        void Start()
        {
            // Level 1 Waves automatisch befüllen, falls leer
            if (waves.Count == 0)
                SetupLevel1Waves();
        }

        // Wird vom UI-Button aufgerufen
        public void StartNextWave()
        {
            if (currentWave >= waves.Count || levelCompleted) return;
            StartCoroutine(SpawnWave(waves[currentWave]));
        }

        IEnumerator SpawnWave(Wave wave)
        {
            OnWaveStarted?.Invoke(currentWave);
            Debug.Log($"[WaveManager] Starting {wave.waveName}");

            foreach (var entry in wave.enemies)
            {
                for (int i = 0; i < entry.count; i++)
                {
                    SpawnEnemy(entry.enemyPrefab);
                    enemiesAlive++;
                    yield return new WaitForSeconds(entry.spawnInterval * GameMenuState.SpawnIntervalMultiplier);
                }
                yield return new WaitForSeconds(wave.delayBetweenGroups * GameMenuState.SpawnIntervalMultiplier);
            }
        }

        void SpawnEnemy(GameObject prefab)
        {
            if (prefab == null || spawnPoint == null) return;

            GameObject go = Instantiate(prefab, spawnPoint.position, Quaternion.identity);
            Enemy enemy = go.GetComponent<Enemy>();
            enemy?.SetWaypoints(waypoints);
        }

        void HandleEnemyRemoved(Enemy e)
        {
            enemiesAlive--;
            if (enemiesAlive <= 0)
                WaveCleared();
        }

        void WaveCleared()
        {
            OnWaveCompleted?.Invoke(currentWave);
            currentWave++;

            if (currentWave >= waves.Count)
            {
                levelCompleted = true;
                OnLevelCompleted?.Invoke();
                Debug.Log("[WaveManager] Level 1 abgeschlossen!");
            }
            else
            {
                Debug.Log($"[WaveManager] Wave {currentWave} bereit. Drücke 'Nächste Wave'.");
            }
        }

        // Default Level 1 Setup (3 Waves)
        void SetupLevel1Waves()
        {
            Debug.LogWarning("[WaveManager] Keine Waves konfiguriert. Bitte Prefabs im Inspector zuweisen!");
        }
    }
}
