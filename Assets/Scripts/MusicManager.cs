using UnityEngine;

public class MusicManager : MonoBehaviour
{
    private static MusicManager instance;

    void Awake()
    {
        if (instance != null)
        {
            Destroy(gameObject); // evita duplicar música
            return;
        }

        instance = this;
        DontDestroyOnLoad(gameObject); // mantém entre cenas
    }
}