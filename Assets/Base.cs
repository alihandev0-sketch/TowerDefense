using UnityEngine;
using UnityEngine.SceneManagement;

public class Base : MonoBehaviour
{
    public float baseHp = 500f;
    public GameObject gameOverPanel;

    void Start()
    {
        if (gameOverPanel != null)
            gameOverPanel.SetActive(false);
    }

    public void TakeDamage(float damageAmount)
    {
        baseHp -= damageAmount;

        Debug.Log($"Base took {damageAmount} damage! HP left: {baseHp}");

        if (baseHp <= 0f)
        {
            GameOver();
        }
    }

    private void GameOver()
    {
        if (gameOverPanel != null)
            gameOverPanel.SetActive(true);

        Time.timeScale = 0f;
    }

    public void RestartGame()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}