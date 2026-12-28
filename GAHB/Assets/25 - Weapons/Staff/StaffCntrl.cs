using System.Collections;
using TMPro.Examples;
using UnityEngine;

namespace GAHB
{
    public class StaffCntrl : MonoBehaviour, WeaponIf
    {
        [SerializeField] private GameObject projectilePrefab;
        [SerializeField] private GameObject castPoint;
        [SerializeField] private GameObject player;

        private Animator animator;

        private void Awake()
        { 

        }
         
        private void Start() 
        {
            animator = GetComponent<Animator>();
        }

        private void Update() 
        {

        }

        public void TriggerLiteAttack()
        {
            StartCoroutine(AutomaticFirer());
        }

        public void Attack_Medium()
        {

        }

        public void Attack_Heavy()
        {

        }

        private IEnumerator AutomaticFirer()
        {
            int count = 0;
            Quaternion rotation = player.transform.rotation;
            Vector3 position = castPoint.transform.position;

            while (count < 3)
            {
                GameObject go = Instantiate(
                    projectilePrefab,
                    position,
                    Quaternion.identity
                );

                go.transform.rotation = rotation;   

                yield return new WaitForSeconds(0.2f);

                count++;
            }
        }
    }
}
