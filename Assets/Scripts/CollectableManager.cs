using UnityEngine;

public class CollectableManager : MonoBehaviour
{
    public GameObject coletavelPrefab;
    public int quantidade;
    private Vector2 ultimaPosicao;
    public float distanciaMinima;

    public Vector2 areaMin;
    public Vector2 areaMax;

    public void SpawnColetaveis()
    {
        for (int i = 0; i < quantidade; i++)
        {
            Vector2 pos;
            int tentativas = 0;

            do
            {
                pos = new Vector2(
                    Random.Range(areaMin.x, areaMax.x),
                    Random.Range(areaMin.y, areaMax.y)
                );

                tentativas++;
            }
            while (Vector2.Distance(pos, ultimaPosicao) < distanciaMinima && tentativas < 20);

            ultimaPosicao = pos;

            Instantiate(coletavelPrefab, pos, Quaternion.identity, transform);
        }

        gameController.SetCollectableCount(quantidade);
    }
    
    void Start()
    {
        SpawnColetaveis();
    }
}