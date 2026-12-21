using TMPro.Examples;
using UnityEngine;

namespace GAHB
{
    public class StaffCntrl : MonoBehaviour, WeaponIf
    {
        [SerializeField] private GameObject projectilePrefab;
        [SerializeField] private GameObject castPoint;

        private void Awake()
        { 

        }
         
        private void Start() 
        {

        }

        private void Update() 
        {

        }

        public void Attack_Lite()
        {
            GameObject go = Instantiate(
                projectilePrefab,
                castPoint.transform.position,
                transform.rotation
            );
        }

        public void Attack_Medium()
        {

        }

        public void Attack_Heavy()
        {

        }
    }
}
