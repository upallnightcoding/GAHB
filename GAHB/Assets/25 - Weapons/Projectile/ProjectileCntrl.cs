using GAHB;
using UnityEngine;

public class ProjectileCntrl : MonoBehaviour
{
    [SerializeField] private ProjectileSO projectileSO;
    
    void Start()
    {
        GameObject go = Instantiate(
            projectileSO.projectilePrefab, 
            gameObject.transform.position, 
            Quaternion.identity
        );

        go.GetComponent<Rigidbody>().AddForce(gameObject.transform.forward * projectileSO.force, ForceMode.Impulse);

        //GameObject go = Instantiate(projectilePrefab, startPoint + direction * offset, Quaternion.identity);
        //go.GetComponent<Rigidbody>().AddForce(direction * weapon.force, ForceMode.Impulse);
        //go.GetComponent<ProjectileCntrl>().SetDamage(weapon.damage, weapon.destroyPrefab);
        //Destroy(go, weapon.destroyTiming);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
