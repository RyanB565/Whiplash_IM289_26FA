using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CapacitySystem : MonoBehaviour
{
    [System.Serializable]
    public class Wave
    {
        public string waveName;
        public int capacitybudget;
        public List<CapacityData> availableEnemies;

        [Header("Music")]
        public float musicStopTime = 30f;
    }

    [Header("Waves")]
    [SerializeField] private List<Wave> waves;

    [Header("Gerald(Boss) Settings")]
    [SerializeField] private GameObject bossPrefab;
    [SerializeField] private Transform bossSpawnLocation;

    [Header("Random Spawn Area")]
    [SerializeField] private Vector2 spawnAreaCenter = Vector2.zero;
    [SerializeField] private Vector2 spawnAreaSize = new Vector2(18f, 9.5f);

    [Header("Spawn Settings")]
    [SerializeField] private float spawnDelay;
    [SerializeField] private float minDistanceFromPlayer = 4f;

    [SerializeField] private List<GameObject> spawnedEnemies = new List<GameObject>();

    private Dictionary<GameObject, int> enemiesCosts =
        new Dictionary<GameObject, int>();

    public int currentWave = 0;
    private int currentCapacity;
    private Transform player;
    private Timer time;
    private GameManager gManager;
    private MusicManager backgroundMusic;

    public IReadOnlyList<Wave> Waves => waves;

    void Start()
    {
        time = FindFirstObjectByType<Timer>();
        gManager = FindFirstObjectByType<GameManager>();
        backgroundMusic = FindFirstObjectByType<MusicManager>();

        GenerateEnemiesWave();

        //Debug.Log($"There are {Waves.Count} waves in this game");

        if (Waves.Count == 1)
        {
            Debug.Log("Game Ended: Please add 5 total waves");
        }

        player = GameObject.FindGameObjectWithTag("Player")?.transform;
    }

    private void FixedUpdate()
    {
        if (currentWave >= waves.Count - 0)
        {
            gManager.PlayerDeath();
        }
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireCube(spawnAreaCenter, spawnAreaSize);
    }

    private Vector3 GetRandomSpawnPosition()
    {
        Vector3 pos = Vector3.zero;

        for (int i = 0; i < 10; i++)
        {
            pos = new Vector3(
                Random.Range(spawnAreaCenter.x - spawnAreaSize.x / 2f, spawnAreaCenter.x + spawnAreaSize.x / 2f),
                Random.Range(spawnAreaCenter.y - spawnAreaSize.y / 2f, spawnAreaCenter.y + spawnAreaSize.y / 2f),
                0f
            );

            if (player == null || Vector2.Distance(pos, player.position) >= minDistanceFromPlayer)
            {
                break;
            }
        }

        return pos;
    }

    #region Wave System w/ Timer

    public void WaveSystem()
    {
        currentWave++;
        GenerateEnemiesWave();
    }

    #endregion

    #region Enemies Spawning Method

    public void GenerateEnemiesWave()
    {
        if (currentWave >= waves.Count)
        {
            return;
        }

        if (currentWave == 4)
        {
            SpawnBoss();
            return;
        }

        Wave wave = waves[currentWave];

        if (backgroundMusic != null)
        {
            backgroundMusic.BackgroundMusicPlay(wave.musicStopTime);
        }

        //Give the wave its starting budget.
        currentCapacity = wave.capacitybudget;

        spawnedEnemies.Clear();
        enemiesCosts.Clear();

        StartCoroutine(BuyEnemies(wave));
    }

    private IEnumerator BuyEnemies(Wave wave)
    {
        List<CapacityData> affordableEnemies =
                new List<CapacityData>();

        while (currentCapacity > 0)
        {
            affordableEnemies.Clear();

            //Find all enemies that can currently be afforded.
            foreach (CapacityData enemies in wave.availableEnemies)
            {
                if (enemies.capacityCost <= currentCapacity)
                {
                    affordableEnemies.Add(enemies);
                }
            }

            //Stop if nothing can be afforded.
            if (affordableEnemies.Count == 0)
            {
                break;
            }

            //Randomly choose one affordable enemy.
            int randomIndex =
                Random.Range(0, affordableEnemies.Count);

            CapacityData chosenEnemies =
                affordableEnemies[randomIndex];

            yield return new WaitForSeconds(spawnDelay);

            //Spend the enemies cost.
            currentCapacity -= chosenEnemies.capacityCost;

            //Spawn the enemies.
            SpawnEnemies(chosenEnemies);
        }
    }

    #endregion

    #region Spawning Method

    private void SpawnEnemies(CapacityData enemies)
    {
        if (currentWave == 5)
        {
            return;
        }

        Vector3 spawnPosition = GetRandomSpawnPosition();

        // Create the Enemy.
        GameObject newEnemies = Instantiate(
            enemies.enemyPrefab,
            spawnPosition,
            Quaternion.identity
        );

        // Add it to the spawned enemy list.
        spawnedEnemies.Add(newEnemies);

        // Remember how much this enemies cost.
        enemiesCosts.Add(
            newEnemies,
            enemies.capacityCost
        );


    }

    public void ClearEnemies()
    {
        StopAllCoroutines();

        foreach (GameObject enemy in spawnedEnemies)
        {
            if (enemy != null)
            {
                Destroy(enemy);
            }
        }

        spawnedEnemies.Clear();
        enemiesCosts.Clear();

        Debug.Log("All the remaining enemies are cleared.");
    }

    #endregion

    #region Boss Spawing Method

    public void SpawnBoss()
    {
        if (bossPrefab == null || bossSpawnLocation == null)
        {
            Debug.Log("Boss Prefab or Boss SpawnLocation is not assigned");
            return;
        }

        Instantiate(bossPrefab, bossSpawnLocation.position, Quaternion.identity);

        Debug.Log("Boss Wave Started");
    }

    #endregion

    #region Death Method

    /// <summary>
    /// Call this in the enemies death script to give back the capacity
    /// </summary>
    /// <param name="deadEnemy"></param>
    public void EnemyDied(GameObject deadEnemy)
    {
        //Make sure this enemy belongs to the spawner.
        if (!enemiesCosts.ContainsKey(deadEnemy))
        {
            return;
        }

        //Get the cost of the enemy that died.
        int returnedCost =
            enemiesCosts[deadEnemy];

        //Return that cost to the budget.
        currentCapacity += returnedCost;

        //Remove the dead enemy from our tracking lists.
        enemiesCosts.Remove(deadEnemy);
        spawnedEnemies.Remove(deadEnemy);

        //Buy a new enemy using the returned budget.
        StartCoroutine(BuyEnemies(waves[currentWave]));

        //Debug.Log($"Cacpacity Returned - Total: {currentCapacity} ");
    }

    #endregion

}
