using GAHB;
using UnityEngine;

public class PlayerAnimationEvents : MonoBehaviour
{
    private WeaponsCntrl weapon;

    public void Start()
    {
        weapon = GetComponent<WeaponsCntrl>();

    }
   public void WeaponFire()
    {
        Debug.Log("Player Animation Event Weapon Fire ...");
        weapon.Attack_Lite();
    }
}
