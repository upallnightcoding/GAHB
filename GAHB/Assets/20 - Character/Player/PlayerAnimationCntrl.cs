using UnityEngine;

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

    private static readonly int SpeedHash =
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

        //if (speed < idleThreshold)
          //  speed = 0f;

        Debug.Log($"Speed: {speed}");

        animator.SetFloat(
            SpeedHash,
            speed,
            animationSmoothTime,
            Time.deltaTime
        );
    }
}
