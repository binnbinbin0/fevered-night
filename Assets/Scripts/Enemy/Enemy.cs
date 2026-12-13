using System.Collections;
using UnityEngine;

public class Enemy : MonoBehaviour
{

    [SerializeField] private float maxHealth;
    [SerializeField] private float moveSpeed;
    [SerializeField] private float attackCooldown;
    private float currentHealth;
    private Rigidbody2D rigidBody;
    private Collider2D collider;
    private Animator animator;

    private Statue statue;
    private Vector3 target;
    private bool arrived = false;

    private float arriveOffset;

    private LayerMask collisionLayer;

    private void Awake()
    {
        rigidBody = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        collider = GetComponent<Collider2D>();
        arriveOffset = Random.Range(0.1f, 0.8f);
    }

    public void Damage(float damage)
    {
        currentHealth -= damage;

        if (currentHealth <= 0)
        {
            UIManager.Instance.AddFever(100);
            AudioManager.Instance.PlaySFX(SFX.ENEMY_HIT);
            Destroy(gameObject);
        }
    }


    public void Init(Statue statue, Transform target, LayerMask collisionLayer)
    {
        this.statue = statue;
        this.target = target.position;

        // FUCK UNITY
        // THIS AINT WORKING AGAINST COMPOSITE COLLIDER
        //collider.excludeLayers &= ~collisionLayer;
        //rigidBody.excludeLayers &= ~collisionLayer;

        this.collisionLayer = collisionLayer;

    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        // this is kinda stupid but works

        if ((collisionLayer.value & (1 << collision.gameObject.layer)) == 0)
        {
            Physics2D.IgnoreCollision(collider, collision.collider);
        }
    }


    private void FixedUpdate()
    {
        if (arrived) return;


        if (Mathf.Abs((target - transform.position).x) < arriveOffset)
        {
            // too close just attack at this point
            animator.SetBool("Arrived", true);
            StartCoroutine(AttackCycle());
            arrived = true;

        }

        if ((target - transform.position).x > 0)
        {
            rigidBody.linearVelocityX = moveSpeed;
        }
        else
        {
            rigidBody.linearVelocityX = -moveSpeed;
        }

    }

    private IEnumerator AttackCycle()
    {
        Attack();
        yield return new WaitForSeconds(attackCooldown);
        StartCoroutine(AttackCycle());

    }

    private void Attack()
    {
        // animation and damaging statue
        animator.SetTrigger("Attack");
        statue.Damage(1);

    }

    

}


