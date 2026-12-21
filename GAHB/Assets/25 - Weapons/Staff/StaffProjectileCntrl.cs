using UnityEngine;

public class StaffProjectileCntrl : MonoBehaviour
{
    [SerializeField] private StaffProjectileSO projectile;

    void Start()
    {
        GameObject muzzle = Instantiate(projectile.muzzleFlashPrefab, transform.position, Quaternion.identity);
    }

    void Update()
    {
        
    }
}
