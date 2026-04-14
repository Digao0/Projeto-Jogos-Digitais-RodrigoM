using UnityEngine;

public static class gameController
{
    private static int collectableCount;
    
    public static float survivalTime;
    
    public static int playerHealth;
    
    public static int score;
    
    public static float timeLeft;
    
    public static bool gameOver = false;

    public static bool roundFinished
    {
        get { return collectableCount <= 0; }
    }
    
    
    public static void UpdateTime(float delta)
    {
        timeLeft -= delta;
        
        if (!gameOver)
        {
            survivalTime += delta;
        }
    }

    public static void AddTime(float amount)
    {
        timeLeft += amount;
    }

    public static bool timeOver
    {
        get { return timeLeft <= 0; }
    }

    public static void Init()
    {
        //collectableCount = 4;
        survivalTime = 0f;
        score = 0;
        playerHealth = 3;
        timeLeft = 4f;
        gameController.gameOver = false;
    }
    
    public static void SetCollectableCount(int count)
    {
        collectableCount = count;
    }

    public static void Collect()
    {
        collectableCount--;
    }
    
    public static void AddScore(int amount)
    {
        score += amount;
    }

}
