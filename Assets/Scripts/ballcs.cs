using UnityEngine;

public class ball : MonoBehaviour
{
    private Rigidbody2D rb;
    public float speed;
    public Vector2 direction;
    public int brickCount = 0;
    public scoreManager score;
    public AudioSource audioSource;
    public AudioClip paddleHitSound;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        direction = new Vector2(-1, -1).normalized; // Ball starts moving left and down
        score = GameObject.FindWithTag("logic").GetComponent<scoreManager>();
        audioSource = GetComponent<AudioSource>();
    }

    void Update()
    {
        rb.linearVelocity = direction * speed;
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("paddle1"))
        {
            direction.x = -direction.x;
            score.SetCurrentPlayer(2); // Switch to Player 2
            PlayPaddleHitSound();
        }
        else if (collision.gameObject.CompareTag("paddle2"))
        {
            direction.x = -direction.x;
            score.SetCurrentPlayer(1); // Switch to Player 1
            PlayPaddleHitSound();
        }
        else if (collision.gameObject.CompareTag("brick"))
        {
            direction.y = -direction.y;
            Destroy(collision.gameObject);
            brickCount++;
            score.addScore(1); // Add point to current player
        }
        else if (collision.gameObject.CompareTag("topWall"))
        {
            direction.y = -direction.y;
        }
        else if (collision.gameObject.CompareTag("bottomWall"))
        {
            direction.y = -direction.y;
        }
        else if (collision.gameObject.CompareTag("leftWall"))
        {
            direction.x = -direction.x;
            score.addScore(0); // Current player scores when ball hits side wall
        }
        else if (collision.gameObject.CompareTag("rightWall"))
        {
            direction.x = -direction.x;
            score.addScore(0); // Current player scores when ball hits side wall
        }
    }

    void PlayPaddleHitSound() // Plays sound effect when ball hits a paddle
    {
        if (audioSource != null && paddleHitSound != null)
        {
            audioSource.PlayOneShot(paddleHitSound);
        }
    }
}