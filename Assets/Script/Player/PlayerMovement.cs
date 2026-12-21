using UnityEngine;

[RequireComponent(typeof(CharacterController))]
[RequireComponent(typeof(PlayerInputReader))]
public class PlayerMovement : MonoBehaviour
{
    [SerializeField] private Transform cameraTransform;
    [SerializeField] private Animator animator;
    [SerializeField] private float walkSpeed = 1.8f;
    [SerializeField] private float sprintSpeed = 4f;
    [SerializeField] private float rotationSpeed = 10f;
    [SerializeField] private float gravity = -9.81f;
    [SerializeField] private float jumpHeight = 1.2f;
    [SerializeField] private bool checkGround = true;

    private CharacterController controller;
    private PlayerInputReader input;
    private float verticalVelocity;
    private float currentSpeed;
    private bool isGrounded;

    void Awake()
    {
        controller = GetComponent<CharacterController>();
        input = GetComponent<PlayerInputReader>();
    }

    void Update()
    {
        Vector3 direction = GetMoveDirection();
        RotateCharacter(direction);
        Sprint();
        Jump();
        MoveCharacter(direction);
        UpdateAnimator(direction);
    }

    private Vector3 GetMoveDirection()
    {
        Vector3 forward = cameraTransform.forward;
        Vector3 right = cameraTransform.right;
        forward.y = 0f;
        right.y = 0f;
        forward.Normalize();
        right.Normalize();

        Vector3 direction = forward * input.Move.y + right * input.Move.x;
        return Vector3.ClampMagnitude(direction, 1f);
    }

    private void RotateCharacter(Vector3 direction)
    {
        if (direction.sqrMagnitude < 0.001f) return;
        Quaternion target = Quaternion.LookRotation(direction);
        transform.rotation = Quaternion.Slerp(transform.rotation, target, 1 - Mathf.Exp(-rotationSpeed * Time.deltaTime));
    }

    private void Sprint()
    {
        currentSpeed = input.Sprint ? sprintSpeed : walkSpeed;
    }

    private void Jump()
    {
        if (!input.ConsumeJump()) return;
        if (checkGround && !isGrounded) return;

        verticalVelocity = Mathf.Sqrt(jumpHeight * -2f * gravity);
        animator.SetTrigger("Jump");
    }

    private void MoveCharacter(Vector3 direction)
    {
        verticalVelocity += gravity * Time.deltaTime;

        Vector3 velocity = direction * currentSpeed;
        velocity.y = verticalVelocity;
        CollisionFlags flags = controller.Move(velocity * Time.deltaTime);

        isGrounded = (flags & CollisionFlags.Below) != 0;
        if (isGrounded && verticalVelocity < 0f)
            verticalVelocity = -2f;
        if ((flags & CollisionFlags.Above) != 0 && verticalVelocity > 0f)
            verticalVelocity = 0f;
    }

    private void UpdateAnimator(Vector3 direction)
    {
        bool isMoving = direction.sqrMagnitude > 0.001f;

        animator.SetBool("isWalking", isMoving);
        animator.SetBool("isRunning", isMoving && input.Sprint);
        animator.SetBool("isGrounded", isGrounded);
        animator.SetBool("isFalling", !isGrounded && verticalVelocity < 0f);
    }
}
