    using UnityEngine;

    public class Player : MonoBehaviour
    {
        private Rigidbody2D rb;
        private AudioSource audioSource;
        public float speed;
        
        private Animator animator;
        private SpriteRenderer spriteRenderer;
        
        //sons
        public AudioClip somMoeda;
        public AudioClip somDano;
        
        // Start is called once before the first execution of Update after the MonoBehaviour is created
        void Start()
        {
            rb = GetComponent<Rigidbody2D>();
            audioSource = GetComponent<AudioSource>();
            
            animator = GetComponent<Animator>();
            spriteRenderer = GetComponent<SpriteRenderer>();
            
        }

        // Update is called once per frame
        void FixedUpdate()
        {
            float moveHorizontal = Input.GetAxisRaw("Horizontal");
            float moveVertical = Input.GetAxisRaw("Vertical");
            
            Vector2 movement = new Vector2(moveHorizontal, moveVertical);
            
            rb.MovePosition(rb.position + movement.normalized * speed * Time.fixedDeltaTime);
            
            animator.SetFloat("moveX", moveHorizontal);
            animator.SetFloat("moveY", moveVertical);
            
            if (moveHorizontal != 0)
            {
                spriteRenderer.flipX = moveHorizontal < 0;
            }
            
            
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (other.CompareTag("coletavel"))
            {
                audioSource.PlayOneShot(somMoeda);
                gameController.Collect();
                Destroy(other.gameObject);
                gameController.AddTime(3f); // +3 segundos por queijo
                gameController.AddScore(10); // Pontuacao
                
            }
        }
    }
