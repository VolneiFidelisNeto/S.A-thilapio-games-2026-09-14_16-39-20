using System.Collections.Generic;
using UnityEngine;

using System.Collections;

/// <summary>
/// Gera inimigos em um ou mais pontos do mapa 2D.
/// Coloque este script em um GameObject vazio, arraste o prefab do inimigo
/// e adicione os pontos de spawn na lista.
/// </summary>
public class EnemySpawner : MonoBehaviour
{
    public enum SpawnMode
    {
        Random,      // escolhe um ponto aleatório a cada spawn
        Sequential,  // alterna entre os pontos em ordem (1, 2, 3, 1, 2, 3...)
        AllAtOnce    // gera um inimigo em cada ponto ao mesmo tempo
    }

    [Header("Inimigo")]
    [SerializeField] private GameObject enemyPrefab;

    [Header("Pontos de spawn")]
    [Tooltip("Se a lista estiver vazia, usa a posição deste GameObject.")]
    [SerializeField] private List<Transform> spawnPoints = new List<Transform>();
    [SerializeField] private SpawnMode spawnMode = SpawnMode.Random;
    [Tooltip("Raio de variação aleatória em volta de cada ponto (0 = exatamente no ponto).")]
    [SerializeField] private float spawnRadius = 0f;

    [Header("Controle de geração")]
    [SerializeField] private float spawnInterval = 3f;
    [SerializeField] private float initialDelay = 1f;
    [Tooltip("Máximo de inimigos vivos ao mesmo tempo (0 = sem limite).")]
    [SerializeField] private int maxAlive = 5;
    [Tooltip("Total de inimigos a gerar (0 = infinito).")]
    [SerializeField] private int totalToSpawn = 0;
    [SerializeField] private bool spawnOnStart = true;

    private readonly List<GameObject> aliveEnemies = new List<GameObject>();
    private int spawnedCount;
    private int nextPointIndex;
    private Coroutine spawnRoutine;

    private void Start()
    {
        if (spawnOnStart)
            StartSpawning();
    }

    public void StartSpawning()
    {
        if (spawnRoutine == null)
            spawnRoutine = StartCoroutine(SpawnLoop());
    }

    public void StopSpawning()
    {
        if (spawnRoutine != null)
        {
            StopCoroutine(spawnRoutine);
            spawnRoutine = null;
        }
    }

    private IEnumerator SpawnLoop()
    {
        yield return new WaitForSeconds(initialDelay);

        while (totalToSpawn == 0 || spawnedCount < totalToSpawn)
        {
            SpawnStep();
            yield return new WaitForSeconds(spawnInterval);
        }

        spawnRoutine = null;
    }

    // Um "passo" de spawn, de acordo com o modo escolhido
    private void SpawnStep()
    {
        aliveEnemies.RemoveAll(e => e == null);

        if (spawnMode == SpawnMode.AllAtOnce && spawnPoints.Count > 0)
        {
            foreach (Transform point in spawnPoints)
            {
                if (!CanSpawnMore()) break;
                SpawnAt(point);
            }
        }
        else if (CanSpawnMore())
        {
            SpawnAt(PickPoint());
        }
    }

    private bool CanSpawnMore()
    {
        bool underAliveLimit = maxAlive == 0 || aliveEnemies.Count < maxAlive;
        bool underTotal = totalToSpawn == 0 || spawnedCount < totalToSpawn;
        return underAliveLimit && underTotal;
    }

    private Transform PickPoint()
    {
        if (spawnPoints.Count == 0) return null;

        if (spawnMode == SpawnMode.Sequential)
        {
            Transform p = spawnPoints[nextPointIndex % spawnPoints.Count];
            nextPointIndex++;
            return p;
        }

        return spawnPoints[Random.Range(0, spawnPoints.Count)];
    }

    /// <summary>Gera um inimigo em um ponto específico (null = posição do spawner).</summary>
    public GameObject SpawnAt(Transform point)
    {
        if (enemyPrefab == null)
        {
            Debug.LogWarning("EnemySpawner: nenhum prefab de inimigo atribuído.", this);
            return null;
        }

        Vector3 pos = point != null ? point.position : transform.position;

        if (spawnRadius > 0f)
        {
            Vector2 offset = Random.insideUnitCircle * spawnRadius;
            pos += new Vector3(offset.x, offset.y, 0f);
        }
        pos.z = 0f; // mantém no plano 2D

        GameObject enemy = Instantiate(enemyPrefab, pos, Quaternion.identity);
        aliveEnemies.Add(enemy);
        spawnedCount++;
        return enemy;
    }

    // Mostra os pontos e o raio de spawn na janela Scene
    private void OnDrawGizmos()
    {
        Gizmos.color = Color.red;
        float r = Mathf.Max(spawnRadius, 0.25f);

        if (spawnPoints == null || spawnPoints.Count == 0)
        {
            Gizmos.DrawWireSphere(transform.position, r);
            return;
        }

        foreach (Transform p in spawnPoints)
        {
            if (p != null)
                Gizmos.DrawWireSphere(p.position, r);
        }
    }
}