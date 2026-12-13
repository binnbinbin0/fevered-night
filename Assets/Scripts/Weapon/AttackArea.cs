using UnityEngine;

public class AttackArea : MonoBehaviour
{

    [SerializeField] private float damage;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        Enemy enemy = collision.GetComponent<Enemy>();
        
        if (enemy != null)
        {
            enemy.Damage(damage);
            OnCollision();
        }
    }

    protected virtual void OnCollision()
    {
        
    }

}
