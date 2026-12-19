using UnityEngine;
using UnityEngine.EventSystems;
using System;

public class Player : MonoBehaviour
{
    //public static Player Instance { get; private set; }

    //[SerializeField] private PlayerInput playerInputs;

    //public ShiftGravity shiftGravity;
    //public GradualSpeedIncreaser gradualSpeedIncreaser;
    private Rigidbody rb;

    [Header("Movement")]
    [SerializeField] private float moveSpeed;
    [SerializeField] private float normalMoveSpeed = 2f;

    [Header("Front Object Detection")]
    [SerializeField] private float playerLowerPoint = -1.38f;
    [SerializeField] private float playerUpperPoint = 0.85f;
    [SerializeField] private float playerRadius = 0.5f;
    private bool canMove = false;

    [Header("Jumping")]
    [SerializeField] private float jumpForce = 5f;
    [SerializeField] private float jumpCheckCoolDownDuration = 0.1f;
    private bool isJumping = false;
    private bool isFalling = false;
    private bool canCheckIsJumping = false;
    private float jumpCheckCoolDown = 0f;

    [Header("Ground Check")]
    [SerializeField] private Transform groundCheckPointTransform;
    [SerializeField] private float groundCheckRadius = 0.2f;
    [SerializeField] private LayerMask groundCheckLayerMask;

    //Dashing
    [Header("Dashing")]
    [Space(10)]
    [SerializeField] private float dashForce = 15f;
    [SerializeField] private float dashTime = 0.5f;
    private bool canDash = false;
    private float dashTimer;
    private bool isDashing = false;


    //Damage to Player
    private bool isDamaging = false;


    private void Awake()
    {
        //Instance = this;
        moveSpeed = normalMoveSpeed;
    }

    private void Start()
    {
        rb = GetComponent<Rigidbody>();
        AllReferenceScript.Instance.input.onDash += PlayerInput_OnDash;
        AllReferenceScript.Instance.input.onJump += PlayerInput_OnJump;
        jumpCheckCoolDown = 0f;
    }

    private void Update()
    {
        DashTimer();
        IsJumping();
        IsFalling();
    }

    private void FixedUpdate()
    {
        HandleMovement();

        //if (!isDashing && !IsGrounded() && !canDash)
        //{
        //    Vector3 lv = rb.linearVelocity;
        //    lv.x = 0;
        //    rb.linearVelocity = lv;
        //}
    }
    private void OnDisable()
    {
        AllReferenceScript.Instance.input.onDash -= PlayerInput_OnDash;
        AllReferenceScript.Instance.input.onJump -= PlayerInput_OnJump;
    }

    private void PlayerInput_OnJump(object sender, EventArgs args)
    {
        Jump();
    }

    private void PlayerInput_OnDash(object sender, EventArgs args)
    {
        StartDash();
    }

    private void HandleMovement()
    {
        Vector3 moveDir = transform.right.normalized;
        canMove = CheckCanMove(moveDir, playerRadius);

        if (IsPlayerDashing() || GetIsDamaging())
        {
            return;
        }

        Vector3 velocity = rb.linearVelocity;

        if (!canMove)
        {
            velocity.x = 0f;
            rb.linearVelocity = velocity;
            return;
        }

        float horizontalVelocity = moveSpeed;

        velocity.x = moveDir.x * horizontalVelocity;

        rb.linearVelocity = velocity;
    }

    #region Dash

    private void DashTimer()
    {
        CheckForDash();

        if (isDashing)
        {
            dashTimer += Time.deltaTime;
            if (dashTimer > dashTime)
            {
                isDashing = false;
            }
        }
    }

    private void StartDash()
    {
        if (GetIsDamaging())
            return;

        if (canMove && canDash && !IsGrounded())
        {
            canDash = false;
            dashTimer = 0f;
            isDashing = true;

            Vector3 lv = rb.linearVelocity;
            lv.y = 0f; // this is to look player has no effect with gravity while dashing.
            rb.linearVelocity = lv;

            rb.AddForce(transform.right * dashForce, ForceMode.Impulse);

        }
    }

    private void CheckForDash()
    {
        if (IsGrounded())
        {
            canDash = true;
        }
    }

    #endregion

    #region Jump
    private void Jump()
    {
        if (IsGrounded())
        {
            canCheckIsJumping = false;
            jumpCheckCoolDown = 0f;
            isJumping = true;

            Vector3 gravityDir = AllReferenceScript.Instance.shiftGravity.isGravityShifted ? Vector3.down : Vector3.up; //shiftGravity.isGravityShifted ? Vector3.down : Vector3.up;
            Vector3 velocity = rb.linearVelocity;
            velocity.y = 0f;

            rb.linearVelocity = velocity;
            rb.AddForce(gravityDir * jumpForce, ForceMode.Impulse);
        }
    }

    #endregion

    private bool CheckCanMove(Vector3 moveDir, float moveDistance)
    {
        bool canMove = !Physics.CapsuleCast(transform.position + (Vector3.up * playerUpperPoint), transform.position + (Vector3.up * playerLowerPoint), playerRadius, moveDir, moveDistance);
        return canMove;
    }

    public bool IsGrounded()
    {
        bool isGrounded = Physics.CheckSphere(groundCheckPointTransform.position, groundCheckRadius, groundCheckLayerMask);
        return isGrounded;
    }

    public bool IsPlayerDashing()
    {
        return isDashing;
    }

    public float GetPlayerMoveSpeed()
    {
        return moveSpeed;
    }

    public void SetPlayerMoveSpeed(float moveSpeed)
    {
        this.moveSpeed = moveSpeed;
    }

    private void IsJumping()
    {
        if (isJumping)
        {
            jumpCheckCoolDown += Time.deltaTime;
            if (jumpCheckCoolDown > jumpCheckCoolDownDuration)
            {
                canCheckIsJumping = true;
            }
        }

        if (IsGrounded() && canCheckIsJumping)
        {
            isJumping = false;
        }
    }

    public bool GetIsJumping()
    {
        return isJumping;
    }

    private void IsFalling()
    {
        if (!IsGrounded() && !isJumping)
        {
            isFalling = true;
        }
        else
        {
            isFalling = false;
        }
    }

    public bool GetIsFalling()
    {
        return isFalling;
    }

    public bool GetIsDamaging()
    {
        return isDamaging;
    }

    public void SetIsDamaging(bool isDamage)
    {
        isDamaging = isDamage;
    }

    private void OnDrawGizmos()
    {
        Vector3 moveDir = transform.right.normalized;
        Gizmos.DrawLine(transform.position + (Vector3.up * playerUpperPoint), (transform.position + (Vector3.up * playerUpperPoint)) + moveDir);
        Gizmos.DrawLine(transform.position + (Vector3.up * playerLowerPoint), (transform.position + (Vector3.up * playerLowerPoint)) + moveDir);
        Gizmos.DrawSphere(transform.position, playerRadius);
        Gizmos.DrawSphere(groundCheckPointTransform.position, groundCheckRadius);
    }


}
