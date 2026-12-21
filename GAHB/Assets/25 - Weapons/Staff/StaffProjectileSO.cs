using UnityEngine;

[CreateAssetMenu(fileName = "StaffProjectileSO", menuName = "Scriptable Objects/Staff Projectile")]
public class StaffProjectileSO : ScriptableObject
{
    public GameObject muzzleFlashPrefab;
    public GameObject trailPrefab;
    public GameObject impactPrefab;

    public float speed = 0.0f;
    
}
