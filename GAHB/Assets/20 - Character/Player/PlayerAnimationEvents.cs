using GAHB;
using UnityEngine;

public class PlayerAnimationEvents : MonoBehaviour
{
    private WeaponsCntrl weapon;

    public void Start()
    {
        weapon = GetComponent<WeaponsCntrl>();

    }
   public void TriggerLiteAttackEvent()
    {
        weapon.TriggerLiteAttack();
    }
}
