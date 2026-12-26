using UnityEngine;

namespace GAHB
{
    public class WeaponsCntrl : MonoBehaviour
    {
        private WeaponIf weapon;

        void Start()
        {
            weapon = GetComponent<StaffCntrl>();
        }

        void Update()
        {

        }

        public void TriggerLiteAttack()
        {
            weapon.TriggerLiteAttack();
        }

        public void Attack_Medium()
        {

        }

        public void Attack_Heavy()
        {

        }
    }

    public interface WeaponIf
    {
        public void TriggerLiteAttack();
        public void Attack_Medium();
        public void Attack_Heavy();
    }
}
