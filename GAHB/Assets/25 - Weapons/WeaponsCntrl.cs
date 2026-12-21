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

        public void Attack_Lite()
        {
            weapon.Attack_Lite();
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
        public void Attack_Lite();
        public void Attack_Medium();
        public void Attack_Heavy();
    }
}
