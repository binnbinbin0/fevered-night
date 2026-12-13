using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{

    public static PlayerMovement Instance { get; private set; }

    [SerializeField] private float moveSpeed;
    [SerializeField] private float jumpPower;
    private Rigidbody2D rigidBody;
    private Animator animator;
    private SpriteRenderer spriteRenderer;

    private float move;
    private GroundCheck groundCheck;


    private void Awake()
    {
        rigidBody = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        groundCheck = GetComponentInChildren<GroundCheck>();
        spriteRenderer = GetComponent<SpriteRenderer>();

        move = 0;
        Instance = this;
    }

    public void Fever()
    {
        moveSpeed = 12;
        jumpPower = 10;
    }

    public void UnFever()
    {
        moveSpeed = 6;
        jumpPower = 7;
    }

    public void OnMove(InputAction.CallbackContext ctx)
    {
        move = ctx.ReadValue<float>();

        if (move != 0)
        {
            if (move < 0)
            {
                transform.localScale = new Vector3(-1, 1, 1);
            }
            else
            {
                transform.localScale = new Vector3(1, 1, 1);
            }

        }

        

    }

    public void OnJump(InputAction.CallbackContext ctx)
    {
        if (ctx.performed)
        {
            TryJump();
        }
    }

    public void OnFall(InputAction.CallbackContext ctx)
    {
        // this one makes fall fast
        if (ctx.performed)
        {
            rigidBody.linearVelocityY = -10;
        }
    }

    private void TryJump()
    {
        if (groundCheck.isGrounded)
        {
            rigidBody.linearVelocityY = jumpPower;
        }

    }

    private void FixedUpdate()
    {
        rigidBody.linearVelocityX = move * moveSpeed;

        animator.SetBool("Walk", move != 0);
        animator.SetBool("InAir", !groundCheck.isGrounded);
    }

    

}
