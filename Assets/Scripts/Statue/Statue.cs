using System.Collections;
using UnityEngine;

public class Statue : MonoBehaviour
{

    private SpriteRenderer spriteRenderer;

    [SerializeField] private float maxHealth;


    [SerializeField] private float state1;
    [SerializeField] private Sprite state1Sprite;
    [SerializeField] private float state2;
    [SerializeField] private Sprite state2Sprite;
    [SerializeField] private float state3;
    [SerializeField] private Sprite state3Sprite;

    [SerializeField] private Sprite state4Sprite;

    [SerializeField] private Sprite whiteSprite;

    private Sprite baseSprite;
    private float health;

    private Coroutine coroutine = null;

    private void Awake()
    {
        health = maxHealth;
        spriteRenderer = GetComponent<SpriteRenderer>();
        baseSprite = state1Sprite;
    }

    public void Damage(float damage)
    {
        health -= damage;
        AudioManager.Instance.PlaySFX(SFX.STATUE_HIT);
        if (coroutine != null)
        {
            StartCoroutine(ShowHit());
        }
        else
        {
            StopCoroutine(ShowHit());
            StartCoroutine(ShowHit());
        }

        

        if (health >= state1)
        {
            baseSprite = state1Sprite;
        }
        else if (health >= state2)
        {
            baseSprite = state2Sprite;
        }
        else if (health >= state3)
        {
            baseSprite = state3Sprite;
        }
        else
        {
            baseSprite = state4Sprite;
        }


        if (health <= 0)
        {
            UIManager.Instance.GameOver();

        }
    }

    private IEnumerator ShowHit()
    {
        spriteRenderer.sprite = whiteSprite;
        yield return new WaitForSeconds(0.1f);
        spriteRenderer.sprite = baseSprite;
        coroutine = null;
    }

}
