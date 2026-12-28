using UnityEngine;
using UnityEngine.InputSystem;

namespace GAHB
{
    public class PlayerMovementCntrl : MonoBehaviour
    {
        [Header("Movement Settings")]
        [SerializeField] private float walkSpeed = 2f;
        [SerializeField] private float runSpeed = 1.0f;
        [SerializeField] private float acceleration = 15f;
        [SerializeField] private float deceleration = 20f;
        [SerializeField] private float rotationSpeed = 720f;

        [Header("Gravity Settings")]
        [SerializeField] private float gravity = -9.81f;

        private Transform cameraTransform = null;

        private CharacterController charCntrl;
        private InputReaderCntrl inputReader;

        private Vector3 horizontalVelocity;
        private float verticalVelocity;

        private void Awake()
        {
            charCntrl = GetComponent<CharacterController>();
            inputReader = GetComponent<InputReaderCntrl>();

            cameraTransform = Camera.main.transform;
        }

        private void Update()
        {
            ProcessMovement();
        }

        private void ProcessMovement()
        {
            Vector2 input = inputReader.move;

            Vector3 direction = GetMovementDirection(input);

            float targetSpeed = direction.magnitude;

            float movementSpeed = (targetSpeed >= 0.5f) ? runSpeed : walkSpeed;
            Debug.Log($"Target Speed: {targetSpeed}, Movement Speed: {movementSpeed}");

            Vector3 targetVelocity = direction * targetSpeed;

            //bool isRunning = Keyboard.current != null && Keyboard.current.leftShiftKey.isPressed;

            //float targetSpeed = direction.magnitude * runSpeed;

            //Vector3 targetVelocity = direction * targetSpeed;

            // Apply acceleration or deceleration.
            /*float changeRate = input.sqrMagnitude > 0.001f
                ? acceleration
                : deceleration;

            horizontalVelocity = Vector3.MoveTowards(
                horizontalVelocity,
                targetVelocity,
                changeRate * Time.deltaTime
            );*/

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
            if (charCntrl.isGrounded &&
                verticalVelocity < 0f)
            {
                verticalVelocity = -2f;
            }

            verticalVelocity += gravity * Time.deltaTime;

            // Combine horizontal and vertical velocity.
            //Vector3 movement = horizontalVelocity;
            Vector3 movement = targetVelocity;

            movement.y = verticalVelocity;

            // Physically move the player.
            //charCntrl.Move(
              //  movement * movementSpeed * Time.deltaTime
            //);
        }

        private void xxxProcessMovement()
        {
            Vector2 input = Vector2.ClampMagnitude(inputReader.move, 1f);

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
            if (charCntrl.isGrounded &&
                verticalVelocity < 0f)
            {
                verticalVelocity = -2f;
            }

            verticalVelocity += gravity * Time.deltaTime;

            // Combine horizontal and vertical velocity.
            Vector3 movement = horizontalVelocity;

            movement.y = verticalVelocity;

            // Physically move the player.
            //charCntrl.Move(
              //  movement * 1.5f * Time.deltaTime
            //);
        }

        private Vector3 GetMovementDirection(Vector2 input)
        {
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
    }
}

