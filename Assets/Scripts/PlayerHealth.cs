using UnityEngine;
using System.Collections.Generic;
using System.Collections;
using System;

public class PlayerHealth : MonoBehaviour
{

    public int maxHealth = 3;
    public int currentHealth;

    public HealthUI healthUI;
    private SpriteRenderer spriteRenderer;
    public static event Action OnPlayedDied;
    private Animator animator;
    public float morteDelay = 1f;
    private bool isDead = false;

    void Start()
    {
        healthUI = FindFirstObjectByType<HealthUI>();
        currentHealth = maxHealth;
        healthUI.SetMaxHearts(maxHealth);

        spriteRenderer = GetComponent<SpriteRenderer>();
        animator = GetComponentInChildren<Animator>();
        HealthItem.OnHealthCollect += Heal;
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        Enemy enemy = collision.gameObject.GetComponent<Enemy>();
        if (enemy)
        {
            TakeDamage(enemy.damage);
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        IITem item = collision.GetComponent<IITem>();
        if (item != null)
        {
            item.Collect();
        }
    }


    void Heal(int amount)
    {
        currentHealth += amount;
        if(currentHealth > maxHealth)
        {
            currentHealth = maxHealth;
        }

        healthUI.UpdateHearts(currentHealth);
    }

    void OnDestroy()
    {
        HealthItem.OnHealthCollect -= Heal;
    }

    IEnumerator Die()
    {
        isDead = true;

        
        animator.SetBool("isDead", true);
        

        PlayerController controller = GetComponent<PlayerController>();
        if (controller != null) controller.canMove = false;

        Shooting shooting = FindFirstObjectByType<Shooting>();
        if (shooting != null) shooting.enabled = false;

        yield return new WaitForSeconds(morteDelay);

        OnPlayedDied?.Invoke();
    }


    private void TakeDamage(int damage)
    {
        if (isDead) return;
        currentHealth -= damage;
        healthUI.UpdateHearts(currentHealth);

        if(currentHealth <= 0)
        {

            StartCoroutine(Die());
            // player morreu, animação
        }
    }
}
