using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.InputSystem;

public class FallPlatform : MonoBehaviour
{

    private HashSet<Collider2D> currentPlatformColliders = new();
    private Collider2D playerCollider;

    private void Awake()
    {
        playerCollider = GetComponent<Collider2D>();
    }


    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("FallablePlatform"))
        {
            currentPlatformColliders.Add(collision.collider);
        }
    }

    private void OnCollisionExit2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("FallablePlatform"))
        {
            currentPlatformColliders.Remove(collision.collider);
        }
    }


    public void OnFall(InputAction.CallbackContext ctx)
    {
        if (ctx.performed)
        {
            StartCoroutine(DisableCollision());
        }
    }

    private IEnumerator DisableCollision()
    {

        Collider2D[] targetColliders = currentPlatformColliders.ToArray();
        

        if (targetColliders.Count() > 0)
        {

            foreach (Collider2D targetCollider in targetColliders)
            {
                Physics2D.IgnoreCollision(playerCollider, targetCollider);
                yield return new WaitForSeconds(0.25f);
                Physics2D.IgnoreCollision(playerCollider, targetCollider, false);
            }

        }


        yield return null;
    }

}
