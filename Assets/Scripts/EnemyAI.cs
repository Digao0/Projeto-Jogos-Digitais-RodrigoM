using UnityEngine;

public class EnemyAI : MonoBehaviour
{
    public Transform player;
    public float speed = 3f;
    private float lastHitTime;
    public float hitCooldown = 1f;
    private SpriteRenderer spriteRenderer;


    void Start()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
    }
    void Update()
    {
        if (player == null) return;

        transform.position = Vector2.MoveTowards(
            transform.position,
            player.position,
            speed * Time.deltaTime
        );
        
        float direction = player.position.x - transform.position.x;
        
        if (direction != 0)
        {
            spriteRenderer.flipX = direction > 0;
        }
        
    }
    
    void OnCollisionStay2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            if (Time.time - lastHitTime > hitCooldown)
            {
                
                AudioSource audio = collision.gameObject.GetComponent<AudioSource>();
                Player playerScript = collision.gameObject.GetComponent<Player>();

                if (audio != null && playerScript != null)
                {
                    audio.PlayOneShot(playerScript.somDano);
                }
                
                gameController.playerHealth--;
                lastHitTime = Time.time;

                if (gameController.playerHealth <= 0)
                {
                    gameController.gameOver = true;
                }
            }
        }
    }
}