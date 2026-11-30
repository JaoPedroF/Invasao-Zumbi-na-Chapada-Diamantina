using UnityEngine;
using UnityEngine.UI;             // For UI elements
using UnityEngine.SceneManagement; // For reloading the scene
using System.Collections;
using TMPro;
using System.Collections.Generic;
using UnityEngine.InputSystem;


public class PlayerController : MonoBehaviour
    {
       
        public float speed = 1.0f; // the movement speed of the player
        private Rigidbody2D rb;
        private Vector2 movementDirection;
        private Animator animator;
        public Transform Aim;
        public bool canMove = true;
    private bool isAttack1 = false;
    public float attackDuracao = 0.3f;


    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponentInChildren<Animator>();
    }

void FixedUpdate()
{
      
        if (!canMove || isAttack1) return;

        if (movementDirection != Vector2.zero)
        {
        rb.MovePosition(rb.position + movementDirection * speed * Time.fixedDeltaTime);
        }
}

    public void PlayAttack(Vector2 direction)
    {
        if (isAttack1 || !canMove) return;
        StartCoroutine(AttackRoutine(direction));
    }

    IEnumerator AttackRoutine(Vector2 direction)
    {
        isAttack1 = true;

        animator.SetFloat("InputX", direction.x);
        animator.SetFloat("InputY", direction.y);
        animator.SetFloat("LastInputX", direction.x);
        animator.SetFloat("LastInputY", direction.y);
        animator.SetBool("isAttack1", true);

        yield return new WaitForSeconds(attackDuracao);

        animator.SetBool("isAttack1", false);
        isAttack1 = false;

        if (movementDirection != Vector2.zero)
        {
            animator.SetFloat("InputX", movementDirection.x);
            animator.SetFloat("InputY", movementDirection.y);
        }
    }



    public void HandleMovement(InputAction.CallbackContext context)
    {
        if (!canMove) return;

        float moveX = Input.GetAxisRaw("Horizontal");
        float moveY = Input.GetAxisRaw("Vertical");

        animator.SetBool("isRunning", true);

        if (context.canceled)
        {
            animator.SetBool("isRunning", false);

            if (!isAttack1)
            {
                animator.SetFloat("LastInputX", movementDirection.x);
                animator.SetFloat("LastInputY", movementDirection.y);
            }
        }

        movementDirection = context.ReadValue<Vector2>();

        if (!isAttack1)
        {
            animator.SetFloat("InputX", movementDirection.x);
            animator.SetFloat("InputY", movementDirection.y);
        }

        if (Input.GetKey(KeyCode.W))
    {
        moveY = 1f;
    }

    if (Input.GetKey(KeyCode.S))
    {
        moveY = -1f;
    }

    if (Input.GetKey(KeyCode.D))
    {
        moveX = 1f;
    }

    if (Input.GetKey(KeyCode.A))
    {
        moveX = -1f;
    }

        if (Input.GetKey(KeyCode.LeftShift)) 
        {
            speed = 1.5f; 
        } else {
            speed = 1f;
        }
    movementDirection = new Vector2(moveX, moveY).normalized;
    if (movementDirection != Vector2.zero)
        {
            Aim.up = -movementDirection;
        }
}

}