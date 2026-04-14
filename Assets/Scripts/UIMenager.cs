using UnityEngine;
using TMPro;

public class UIMenager : MonoBehaviour
{
    public GameObject endGamePanel;
    public TextMeshProUGUI timerText;
    public GameObject gameplayUI;
    public CollectableManager collectableManager;
    public Enemy enemySpawner;
    public TextMeshProUGUI healthText;
    public TextMeshProUGUI scoreText;
    public TextMeshProUGUI finalScoreText;
    public TextMeshProUGUI timeSurvivedText;
    
    
    void Start()
    {
        
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        gameController.UpdateTime(Time.deltaTime);
        
        timerText.text = "Tempo: " + Mathf.Ceil(gameController.timeLeft).ToString();
        healthText.text = "Vida: " + gameController.playerHealth.ToString();
        scoreText.text = "Score: " + gameController.score.ToString();
        
        if (gameController.gameOver || gameController.timeOver)
        {
            endGamePanel.SetActive(true);
            gameplayUI.SetActive(false);
            finalScoreText.text = "Pontuação Final: " + gameController.score.ToString();
            timeSurvivedText.text = "Tempo Total: " + Mathf.FloorToInt(gameController.survivalTime) + "s";
            
            Time.timeScale = 0f;
        }
        
        if (gameController.roundFinished)
        {
            collectableManager.SpawnColetaveis();
            enemySpawner.SpawnEnemies();
        }
            
    }
}
