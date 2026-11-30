using UnityEngine;

public class Enemy : MonoBehaviour
{
    public float moveSpeed = 2f;
    Rigidbody2D rb;
    public Transform target;
    Vector2 moveDirection;
    bool isDead = false;
    private ScoreManager scoreManager;

    public float health, maxHealth = 3f;
    public int damage = 1;
    private int abates;
    private bool isChasing;
    private Animator animator;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponentInChildren<Animator>();
    }
    void Start()
    {
        scoreManager = GameObject.Find("GameController").GetComponent<ScoreManager>();
        target = GameObject.FindGameObjectWithTag("Player").transform;
        health = maxHealth;
        animator.Play("Run");
    }
    void Update()
    {
        if (isChasing == true)
        {
            Vector3 direction = (target.position - transform.position).normalized;
            moveDirection = direction;
            rb.linearVelocity = new Vector2(moveDirection.x, moveDirection.y) * moveSpeed;
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.gameObject.tag == "Player")
        {
            if (target == null)
            {
                target = collision.transform;
            }
            isChasing = true;
        }
        
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.gameObject.tag == "Player")
        {
            rb.linearVelocity = Vector2.zero;
            isChasing = false;
        }
    }

    public void TakeDamage(float damage)
    {
        health -= damage;
        if(health <= 0)
        {
            isDead = true;
            scoreManager.UpdateScore(1);
            Destroy(gameObject);
        }
    }
}
