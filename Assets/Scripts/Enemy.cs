using UnityEngine;

public class Enemy : MonoBehaviour
{
    public GameObject enemyPrefab;
    public Transform player;

    public int enemyCount;

    public Vector2 areaMin;
    public Vector2 areaMax;

    public void SpawnEnemies()
    {
        for (int i = 0; i < enemyCount; i++)
        {
            Vector2 pos = new Vector2(
                Random.Range(areaMin.x, areaMax.x),
                Random.Range(areaMin.y, areaMax.y)
            );

            GameObject enemyAI = Instantiate(enemyPrefab, pos, Quaternion.identity);

            // 👇 PASSA O PLAYER PRA ELE
            enemyAI.GetComponent<EnemyAI>().player = player;
        }

        //enemyCount++; // aumenta dificuldade
    }

    void Start()
    {
        SpawnEnemies();
    }
    

}