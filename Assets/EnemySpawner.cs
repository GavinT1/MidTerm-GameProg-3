using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    public GameObject enemyPrefab;   // Drag prefab here in Inspector
    public float spawnInterval = 2f;
    private float timer;

    void Update()
    {
        if (GameController.I == null) return;

        timer += Time.deltaTime;
        if (timer >= spawnInterval)
        {
            timer = 0f;
            Vector3 pos = new Vector3(Random.Range(-10f, 10f), 0f, Random.Range(-10f, 10f));
            Instantiate(enemyPrefab, pos, Quaternion.identity);
        }
    }
}
