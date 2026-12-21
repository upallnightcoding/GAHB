using UnityEngine;

namespace GAHB
{
    public class PlayerCntrl : MonoBehaviour
    {
        private InputReaderCntrl inputReader = null;

        private WeaponsCntrl weapon = null;

        private void Start()
        {
            inputReader = GetComponent<InputReaderCntrl>();
            weapon = GetComponent<WeaponsCntrl>();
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
                    weapon.Attack_Lite();
                    break;
                case InputActionButton.START_CROUCH:
                    Debug.Log($"Start Crouch ... ");
                    break;
                case InputActionButton.END_CROUCH:
                    Debug.Log($"End Crouch ... ");
                    break;
            }
        }
    }
}

