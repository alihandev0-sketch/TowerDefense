using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;
using System.Collections.Generic;

public class Spawner : MonoBehaviour
{
    [Header("Spawn Settings")]
    [SerializeField] private GameObject prefabToSpawn;
    [SerializeField] private float spawnInterval = 3f;

    [Header("Path Points")]
    [SerializeField] private Transform spawnPoint;
    [SerializeField] private Transform[] pathPoints;

    [Header("UI")]
    [SerializeField] private TextMeshProUGUI killText;
    [SerializeField] private GameObject winPanel;

    private float timer;
    private int killCount = 0;

    void Start()
    {
        Time.timeScale = 1f;
        timer = spawnInterval;

        if (winPanel != null)
            winPanel.SetActive(false);

        UpdateUI();
    }

    void Update()
    {
        timer -= Time.deltaTime;

        if (timer <= 0f && killCount < 100)
        {
            SpawnEnemy();
            timer = spawnInterval;
        }
    }

    private void SpawnEnemy()
    {
        if (prefabToSpawn == null) return;

        Vector3 pos = spawnPoint != null ? spawnPoint.position : transform.position;
        Quaternion rot = spawnPoint != null ? spawnPoint.rotation : transform.rotation;

        GameObject enemyObj = Instantiate(prefabToSpawn, pos, rot);

        Enemy enemyScript = enemyObj.GetComponent<Enemy>();
        if (enemyScript != null)
        {
            enemyScript.SetupRoute(new List<Transform>(pathPoints), this);
        }
    }

    public void RegisterKill()
    {
        killCount++;
        UpdateUI();

        if (killCount >= 100)
        {
            if (winPanel != null)
                winPanel.SetActive(true);

            Time.timeScale = 0f;
        }
        else if (killCount % 20 == 0)
        {
            Enemy.IncreaseGlobalStats(10, 5, 10);
        }
    }

    private void UpdateUI()
    {
        if (killText != null)
            killText.text = $"Kills: {killCount} / 100";
    }

    public void Restart()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}