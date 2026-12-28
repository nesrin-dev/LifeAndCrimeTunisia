
using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class PlayerMovement : MonoBehaviour
{
    [Header("References")]
    public Transform cameraTransform;

    [Header("Movement Speeds")]
    public float walkSpeed = 3.5f;
    public float runSpeed = 6.5f;
    public float sprintSpeed = 8.5f;

    [Header("Movement Smoothing")]
    public float acceleration = 12f;
    public float deceleration = 16f;
    public float rotationSpeed = 12f;

    [Header("Jump and Gravity")]
    public float jumpHeight = 1.5f;
    public float gravity = -20f;

    private CharacterController controller;
    private Vector3 verticalVelocity;
    private Vector3 currentMoveVelocity;

    private bool isFirstPerson;

    void Start()
    {
        controller = GetComponent<CharacterController>();
    }

    void Update()
    {
        HandleMovement();
        HandleJumpAndGravity();
    }

    void HandleMovement()
    {
        float horizontal = Input.GetAxisRaw("Horizontal");
        float vertical = Input.GetAxisRaw("Vertical");

        Vector3 input = new Vector3(horizontal, 0f, vertical);
        input = Vector3.ClampMagnitude(input, 1f);

        if (cameraTransform == null)
            return;

        Vector3 cameraForward = cameraTransform.forward;
        Vector3 cameraRight = cameraTransform.right;

        cameraForward.y = 0f;
        cameraRight.y = 0f;

        cameraForward.Normalize();
        cameraRight.Normalize();

        Vector3 moveDirection =
            cameraForward * input.z +
            cameraRight * input.x;

        float targetSpeed = walkSpeed;

        if (Input.GetKey(KeyCode.LeftShift))
        {
            targetSpeed = Input.GetKey(KeyCode.LeftControl)
                ? sprintSpeed
                : runSpeed;
        }

        Vector3 targetVelocity = moveDirection * targetSpeed;

        float smoothSpeed = input.magnitude > 0.1f
            ? acceleration
            : deceleration;

        currentMoveVelocity = Vector3.MoveTowards(
            currentMoveVelocity,
            targetVelocity,
            smoothSpeed * Time.deltaTime
        );

        if (moveDirection.sqrMagnitude > 0.01f)
        {
            Quaternion targetRotation;

            if (!isFirstPerson)
            {
                targetRotation = Quaternion.LookRotation(moveDirection);
            }
            else
            {
                targetRotation = Quaternion.Euler(
                    0f,
                    cameraTransform.eulerAngles.y,
                    0f
                );
            }

            transform.rotation = Quaternion.Slerp(
                transform.rotation,
                targetRotation,
                rotationSpeed * Time.deltaTime
            );
        }
    }

    void HandleJumpAndGravity()
    {
        if (controller.isGrounded && verticalVelocity.y < 0f)
        {
            verticalVelocity.y = -2f;
        }

        if (Input.GetKeyDown(KeyCode.Space) && controller.isGrounded)
        {
            verticalVelocity.y = Mathf.Sqrt(
                jumpHeight * -2f * gravity
            );
        }

        verticalVelocity.y += gravity * Time.deltaTime;

        Vector3 finalMovement =
            currentMoveVelocity + verticalVelocity;

        controller.Move(finalMovement * Time.deltaTime);
    }

    public void SetFirstPerson(bool value)
    {
        isFirstPerson = value;
    }
}
