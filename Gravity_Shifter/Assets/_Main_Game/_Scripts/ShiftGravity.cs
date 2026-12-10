using UnityEngine;
using System;

public class ShiftGravity : MonoBehaviour
{
    private const float GRAVITY = 9.8f;

    public bool isGravityShifted = false;

    //[SerializeField] private PlayerInput playerInput;
    //[SerializeField] private CameraViewFix cameraViewFix;

    [SerializeField] private float gravityMultiplier = 1.5f;
    [SerializeField] private float shiftGravityCooldown = 0.5f;
    [SerializeField] private bool canShiftGravity = true;
    private float cooldownTimer;
    private float gravityDirection = -1f;
    //[SerializeField] private float verticalVelocity = 0f;


    [SerializeField] private float rotateDuration = 1f;
    private float rotateTimer;
    private float remainingRotateDuration;
    private bool isRotating = false;

    private Quaternion startingRotation;
    private Quaternion targetRotation;
    private Rigidbody rb;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
    }

    private void Start()
    {
        AllReferenceScript.Instance.input.onChangeGravity += PlayerInput_ChangeGravity;
        startingRotation = transform.localRotation;
        gravityDirection = -1f;
    }

    private void OnDisable()
    {
        AllReferenceScript.Instance.input.onChangeGravity -= PlayerInput_ChangeGravity;
    }

    private void Update()
    {
        if (isRotating)
        {
            PlayerRotationOngravityChange(startingRotation, targetRotation, remainingRotateDuration);
        }

        if (cooldownTimer < shiftGravityCooldown && !canShiftGravity)
        {
            cooldownTimer += Time.deltaTime;

            if (cooldownTimer >= shiftGravityCooldown)
            {
                canShiftGravity = true;
                cooldownTimer = 0f;
            }
        }
    }

    private void FixedUpdate()
    {
        SimulateGravity();
    }

    private void SimulateGravity()
    {
        if (AllReferenceScript.Instance.player.IsPlayerDashing())
        {
            return;
        }

        Vector3 gravityDir = isGravityShifted ? Vector3.up : Vector3.down;

        if (rb.linearVelocity.y > 32f || rb.linearVelocity.y < -32f)
            return;

        rb.AddForce(GRAVITY * gravityMultiplier * gravityDir, ForceMode.Acceleration);
        //Debug.Log(rb.linearVelocity.y);
    }

    private void PlayerRotationOngravityChange(Quaternion startingRotation, Quaternion targetRotation, float durationRemaining)
    {
        rotateTimer += Time.deltaTime;

        float t = Mathf.Clamp01(rotateTimer / durationRemaining);

        Quaternion rotation = Quaternion.Slerp(startingRotation, targetRotation, t);

        transform.localRotation = rotation;

        if (rotateTimer >= durationRemaining)
        {
            isRotating = false;
            rotateTimer = 0f;
            transform.localRotation = targetRotation;
            //Debug.Log(targetRotation);
        }
    }

    private void PlayerInput_ChangeGravity(object sender, EventArgs args)
    {
        ChangePlayerGravity();
        //cameraViewFix.FixView();
    }

    private void ChangePlayerGravity()
    {
        if (!canShiftGravity)
            return;


        canShiftGravity = false;
        Vector3 v = rb.linearVelocity;
        v.y = 0f;
        rb.linearVelocity = v;


        isGravityShifted = !isGravityShifted;
        //verticalVelocity = 0f;
        gravityDirection = isGravityShifted ? 1f : -1f;
        startingRotation = transform.localRotation;

        if (gravityDirection > 0)
        {
            targetRotation = Quaternion.Euler(180f, 0f, 0f);
            remainingRotateDuration = rotateDuration - rotateTimer;
        }
        else if (gravityDirection < 0)
        {
            targetRotation = Quaternion.Euler(0f, 0f, 0f);
            remainingRotateDuration = rotateDuration - rotateTimer;
        }

        isRotating = true;
        rotateTimer = 0f;
    }


}
