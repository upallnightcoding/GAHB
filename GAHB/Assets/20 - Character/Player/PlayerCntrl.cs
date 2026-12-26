using UnityEngine;

namespace GAHB
{
    public class PlayerCntrl : MonoBehaviour
    {
        private InputReaderCntrl inputReader = null;

        private WeaponsCntrl weapon = null;

        private Animator animator;

        private void Start()
        {
            inputReader = GetComponent<InputReaderCntrl>();
            weapon = GetComponent<WeaponsCntrl>();
            animator = GetComponent<Animator>();
        }

        private void Update()
        {
            ExecuteButtonAction();
        }

        private void ExecuteButtonAction()
        {
            switch (inputReader.inputActionButton)
            {
                case InputActionButton.ATTACK_LITE:
                    StateAttackLite();
                    break;
                case InputActionButton.START_CROUCH:
                    Debug.Log($"Start Crouch ... ");
                    break;
                case InputActionButton.END_CROUCH:
                    Debug.Log($"End Crouch ... ");
                    break;
            }
        }

        private void StateAttackLite()
        {
            animator.SetTrigger("TriggerLiteAttack");
        }
    }
}

