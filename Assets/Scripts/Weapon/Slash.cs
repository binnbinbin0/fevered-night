using System.Collections;
using UnityEngine;

public class Slash : AttackArea
{

    [SerializeField] private float speed;
    [SerializeField] private float activeTime;
    private Rigidbody2D rigidBody;
    private int hits = 2;

    private void Awake()
    {
        rigidBody = GetComponent<Rigidbody2D>();
        rigidBody.linearVelocity = transform.right * speed;
        Destroy(gameObject, activeTime);
    }

    protected override void OnCollision()
    {
        // destroy self or something liek that
        hits -= 1;
        if (hits <= 0)
        {
            Destroy(gameObject);
        }
        
    }


}
