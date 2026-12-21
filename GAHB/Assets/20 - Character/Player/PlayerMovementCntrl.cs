using UnityEngine;
using UnityEngine.InputSystem;

namespace GAHB
{
    public class PlayerMovementCntrl : MonoBehaviour
    {
        [Header("Movement Settings")]
        [SerializeField] private float walkSpeed = 2f;
        [SerializeField] private float runSpeed = 6f;
        [SerializeField] private float acceleration = 15f;
        [SerializeField] private float deceleration = 20f;
        [SerializeField] private float rotationSpeed = 720f;

        [Header("Gravity Settings")]
        [SerializeField] private float gravity = -9.81f;

        [Header("Camera Settings")]
        //[SerializeField] 
        private Transform cameraTransform = null;

        private CharacterController characterController;
        private InputSystem_Actions inputActions;

        private Vector3 horizontalVelocity;
        private float verticalVelocity;

        private void Awake()
        {
            characterController =
                GetComponent<CharacterController>();

            inputActions = new InputSystem_Actions();

            if (cameraTransform == null && Camera.main != null)
                cameraTransform = Camera.main.transform;
        }

        private void Update()
        {
            ProcessMovement();
        }

        private void ProcessMovement()
        {
            // Read keyboard or gamepad input.
            Vector2 input = inputActions
                .Player.Move.ReadValue<Vector2>();

            input = Vector2.ClampMagnitude(input, 1f);

            // Calculate camera-relative direction.
            Vector3 direction = GetMovementDirection(input);

            // Determine walking or running speed.
            bool isRunning =
                Keyboard.current != null &&
                Keyboard.current.leftShiftKey.isPressed;

            float targetSpeed =
                isRunning ? runSpeed : walkSpeed;

            // Calculate desired horizontal velocity.
            Vector3 targetVelocity =
                direction * targetSpeed;

            // Apply acceleration or deceleration.
            float changeRate = input.sqrMagnitude > 0.001f
                ? acceleration
                : deceleration;

            horizontalVelocity = Vector3.MoveTowards(
                horizontalVelocity,
                targetVelocity,
                changeRate * Time.deltaTime
            );

            // Rotate the player toward movement.
            if (direction.sqrMagnitude > 0.001f)
            {
                Quaternion targetRotation =
                    Quaternion.LookRotation(direction);

                transform.rotation =
                    Quaternion.RotateTowards(
                        transform.rotation,
                        targetRotation,
                        rotationSpeed * Time.deltaTime
                    );
            }

            // Apply gravity.
            if (characterController.isGrounded &&
                verticalVelocity < 0f)
            {
                verticalVelocity = -2f;
            }

            verticalVelocity += gravity * Time.deltaTime;

            // Combine horizontal and vertical velocity.
            Vector3 movement = horizontalVelocity;

            movement.y = verticalVelocity;

            // Physically move the player.
            characterController.Move(
                movement * 1.5f * Time.deltaTime
            );
        }

        private Vector3 GetMovementDirection(Vector2 input)
        {
            if (cameraTransform == null)
            {
                return new Vector3(input.x, 0f, input.y);
            }

            Vector3 forward = cameraTransform.forward;
            Vector3 right = cameraTransform.right;

            forward.y = 0f;
            right.y = 0f;

            forward.Normalize();
            right.Normalize();

            return Vector3.ClampMagnitude(
                forward * input.y + right * input.x,
                1f
            );
        }

        private void OnEnable()
        {
            inputActions.Enable();
        }

        private void OnDisable()
        {
            inputActions.Disable();
        }

        private void OnDestroy()
        {
            inputActions.Dispose();
        }
    }
}

