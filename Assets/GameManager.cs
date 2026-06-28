using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    [Header("UI")]
    [SerializeField] private TextMeshProUGUI killCountText;
    [SerializeField] private GameObject victoryPanel;

    [Header("Win Condition")]
    [SerializeField] private int targetKills = 10;

    private int currentKills = 0;
    private bool isGameOver = false;

    void Start()
    {
        Time.timeScale = 1f;

        if (victoryPanel != null)
            victoryPanel.SetActive(false);

        UpdateUI();
    }

    public void AddKill()
    {
        if (isGameOver) return;

        currentKills++;
        UpdateUI();

        if (currentKills >= targetKills)
        {
            WinGame();
        }
    }

    private void UpdateUI()
    {
        if (killCountText != null)
        {
            killCountText.text = $"Kills: {currentKills} / {targetKills}";
        }
    }

    private void WinGame()
    {
        isGameOver = true;

        Debug.Log($"Victory! You killed {targetKills} enemies.");

        if (victoryPanel != null)
            victoryPanel.SetActive(true);

        Time.timeScale = 0f;
    }

    public void RestartGame()
    {
        Time.timeScale = 1f;

        Enemy.ResetGlobalStats();

        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}