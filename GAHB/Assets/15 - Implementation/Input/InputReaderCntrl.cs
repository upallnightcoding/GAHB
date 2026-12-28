using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

namespace GAHB
{
    public class InputReaderCntrl : MonoBehaviour, InputSystem_Actions.IPlayerActions
    {
        private InputSystem_Actions inputActions;

        public bool onAttackSw = false;

        public InputActionButton inputActionButton;

        public Vector2 move = Vector2.zero;

        private void Awake()
        {
            inputActions = new InputSystem_Actions();

            inputActions.Enable();

            inputActions.Player.AddCallbacks(this);

            inputActionButton = InputActionButton.NONE;
        }

        void Start()
        {

        }

        void Update()
        {
            if (inputActions.Player.Attack.WasPressedThisFrame())
            {
                inputActionButton = InputActionButton.ATTACK_LITE;
            } else if (inputActions.Player.Crouch.WasPressedThisFrame())
            {
                inputActionButton = InputActionButton.START_CROUCH;
            }
            else if (inputActions.Player.Crouch.WasReleasedThisFrame())
            {
                inputActionButton = InputActionButton.END_CROUCH;
            } else
            {
                inputActionButton = InputActionButton.NONE;
            }

            move = inputActions.Player.Move.ReadValue<Vector2>();
        }

        public void OnAttack(InputAction.CallbackContext context)
        {
            /*switch (context.phase)
            {
                case InputActionPhase.Started:
                    Debug.Log($"OnAttack ... {context.started}");
                    //onAttackSw = true;
                    break;
                case InputActionPhase.Performed:
                    Debug.Log($"OnAttack ... {context.performed}");
                    onAttackSw = true;
                    break;
                case InputActionPhase.Canceled:
                    Debug.Log($"OnAttack ... {context.canceled}");
                    onAttackSw = false;
                    break;
                default:
                    break;
            }*/
        }

        public void OnCrouch(InputAction.CallbackContext context)
        {

        }

        public void OnInteract(InputAction.CallbackContext context)
        {

        }

        public void OnJump(InputAction.CallbackContext context)
        {

        }

        public void OnLook(InputAction.CallbackContext context)
        {

        }

        public void OnMove(InputAction.CallbackContext context)
        {

        }

        public void OnNext(InputAction.CallbackContext context)
        {

        }

        public void OnPrevious(InputAction.CallbackContext context)
        {

        }

        public void OnSprint(InputAction.CallbackContext context)
        {

        }

        private void OnDestroy()
        {
            inputActions.Dispose(); 
        }

        private void OnEnable()
        {
            inputActions.Player.Enable();
        }

        private void OnDisable()
        {
            inputActions.Player.Disable();
        }
    }

    public enum InputActionButton
    {
        NONE,
        ATTACK_LITE,
        ATTACK_MEDIUM,
        ATTACK_HEAVY,
        START_CROUCH,
        END_CROUCH
    }
}
