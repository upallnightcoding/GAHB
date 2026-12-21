using UnityEngine;

namespace GAHB
{
    public class PlayerAnimationCntrl : MonoBehaviour
{
    [Header("Animation Settings")]

    [SerializeField]
    private Animator animator;

    [SerializeField, Min(0f)]
    private float animationSmoothTime = 0.1f;

    [SerializeField, Min(0f)]
    private float idleThreshold = 0.05f;

    private InputSystem_Actions inputActions;

    private readonly int SpeedHash =
        Animator.StringToHash("Speed");

    private CharacterController characterController;

    private void Awake()
    {
        characterController =
            GetComponent<CharacterController>();
    }

    private void LateUpdate()
    {
        UpdateAnimation();
    }

    private void UpdateAnimation()
    {
        Vector3 velocity = characterController.velocity;

        velocity.y = 0f;

        float speed = velocity.magnitude;

        if (speed < idleThreshold)
            speed = 0f;

        animator.SetFloat(
            SpeedHash,
            speed,
            animationSmoothTime,
            Time.deltaTime
        );
    }
}

    public class PlayerAnimationCntrl2 : MonoBehaviour
    {
        [Header("Animator")]

        [SerializeField]
        private Animator animator;


        [Header("Movement Speeds")]

        [SerializeField] private float walkSpeed = 2f;
        [SerializeField] private float jogSpeed = 4f;
        [SerializeField] private float runSpeed = 6f;


        [Header("Natural Animation Speeds")]

        [SerializeField] private float walkAnimationSpeed = 1.5f;
        [SerializeField] private float jogAnimationSpeed = 3f;
        [SerializeField] private float runAnimationSpeed = 5f;


        [Header("Animation Settings")]

        [SerializeField] private float animationSmoothTime = 0.1f;
        [SerializeField] private float playbackSmoothTime = 0.1f;
        [SerializeField] private float idleThreshold = 0.05f;

        [SerializeField] private float minPlaybackSpeed = 0.5f;
        [SerializeField] private float maxPlaybackSpeed = 2.0f;


        private CharacterController characterController;

        private static readonly int SpeedHash =
            Animator.StringToHash("Speed");

        private static readonly int MotionSpeedHash =
            Animator.StringToHash("MotionSpeed");


        private void Awake()
        {
            characterController =
                GetComponent<CharacterController>();

            if (animator == null)
                animator = GetComponentInChildren<Animator>();

            if (animator == null)
            {
                Debug.LogWarning("Animator not found.", this);
                enabled = false;
            }
        }


        private void LateUpdate()
        {
            UpdateAnimation();
        }


        private void UpdateAnimation()
        {
            // Calculate actual horizontal movement speed.
            Vector3 velocity = characterController.velocity;

            velocity.y = 0f;

            float actualSpeed = velocity.magnitude;

            if (actualSpeed < idleThreshold)
                actualSpeed = 0f;

            // Update the locomotion blend tree.
            animator.SetFloat(
                SpeedHash,
                actualSpeed,
                animationSmoothTime,
                Time.deltaTime
            );

            // Retrieve the current damped blend parameter.
            float blendSpeed = animator.GetFloat(SpeedHash);

            // Calculate animation playback multiplier.
            float playbackSpeed = CalculatePlaybackSpeed(
                actualSpeed,
                blendSpeed
            );

            Debug.Log($"playbackspeed: {playbackSpeed}, actualSpeed: {actualSpeed}, blendSpeed: {blendSpeed}");

            playbackSpeed = 0.7f;

            // Update locomotion playback speed.
            animator.SetFloat(
                MotionSpeedHash,
                playbackSpeed,
                playbackSmoothTime,
                Time.deltaTime
            );
        }


        private float CalculatePlaybackSpeed(
            float actualSpeed,
            float blendSpeed)
        {
            // Keep the idle animation at its normal speed.
            if (actualSpeed < idleThreshold)
                return 1f;

            float naturalSpeed =
                GetNaturalAnimationSpeed(blendSpeed);

            if (naturalSpeed < 0.01f)
                return 1f;

            float multiplier = actualSpeed / naturalSpeed;

            return Mathf.Clamp(
                multiplier,
                minPlaybackSpeed,
                maxPlaybackSpeed
            );
        }


        private float GetNaturalAnimationSpeed(float speed)
        {
            // Idle to Walk.
            if (speed <= walkSpeed)
            {
                float t = Mathf.InverseLerp(
                    0f,
                    walkSpeed,
                    speed
                );

                return Mathf.Lerp(
                    0f,
                    walkAnimationSpeed,
                    t
                );
            }

            // Walk to Jog.
            if (speed <= jogSpeed)
            {
                float t = Mathf.InverseLerp(
                    walkSpeed,
                    jogSpeed,
                    speed
                );

                return Mathf.Lerp(
                    walkAnimationSpeed,
                    jogAnimationSpeed,
                    t
                );
            }

            // Jog to Run.
            float runBlend = Mathf.InverseLerp(
                jogSpeed,
                runSpeed,
                speed
            );

            return Mathf.Lerp(
                jogAnimationSpeed,
                runAnimationSpeed,
                runBlend
            );
        }
    }
}

