using UnityEngine;
using UnityEngine.InputSystem;

public class Sword : MonoBehaviour
{

    [SerializeField] private GameObject attackArea;
    [SerializeField] private float timeToAttack;
    [SerializeField] private GameObject slashObject;
    [SerializeField] private Transform knightTransform;
    [SerializeField] private float slashDistanceOffset;
    [SerializeField] private float slashCooldown;

    private bool attacking;
    private bool canSlash = true;
    private float timer;
    private float slashTimer;
    private Animator animator;

    private void Awake()
    {
        animator = GetComponent<Animator>();
    }

    private void Attack()
    {
        if (attacking && !UIManager.Instance.feverTime) return;

        AudioManager.Instance.PlaySFX(SFX.SWORD);
        attacking = true;
        attackArea.SetActive(attacking);
        timer = timeToAttack;
        SwingAnim();
    }

    private void Slash()
    {
        if (!canSlash && !UIManager.Instance.feverTime) return;


        AudioManager.Instance.PlaySFX(SFX.SWORD);
        canSlash = false;
        slashTimer = slashCooldown;
        // instantiate flying slash
        Vector3 worldMouse = Camera.main.ScreenToWorldPoint(Mouse.current.position.ReadValue());
        Vector3 dir = worldMouse - knightTransform.position;
        dir = dir.normalized;

        float angle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;

        Instantiate(slashObject, knightTransform.position + dir * slashDistanceOffset, Quaternion.Euler(0, 0, angle));

        SwingAnim();
    }

    private void SwingAnim()
    {
        animator.Play("Swing", 0, 0f);
    }

    public void OnAttack(InputAction.CallbackContext ctx)
    {
        if (ctx.performed)
        {
            Attack();
        }

    }

    public void OnSlash(InputAction.CallbackContext ctx)
    {
        if (ctx.performed)
        {
            Slash();
        }
    }


    private void Update()
    {
        timer -= Time.deltaTime;
        slashTimer -= Time.deltaTime;
        if (timer <= 0)
        {
            attackArea.SetActive(false);
        }
        if (slashTimer <= 0)
        {
            canSlash = true;
        }
    }

    public void AnimEnded()
    {
        attacking = false;
    }
}
