using GAHB;
using UnityEngine;

public class Platform_ArenaNS : MonoBehaviour
{
    [SerializeField] private GameObject tileFloorPrefab;
    [SerializeField] private GameObject tileStairsFloorPrefab;

    private Decorator decorator = null;

    private DecoratorTemplate dt = null;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        dt = new DecoratorTemplate(gameObject);

        decorator = new PrefabDecorator(tileFloorPrefab);
        decorator.SetRoationStep(90.0f, 4);
        decorator.SetOffset(new Vector3(0.0f, 4.3f, 0.0f));
        dt.CreateBoard(decorator, -3, 3, 7, 7);

        decorator = new PrefabDecorator(tileStairsFloorPrefab);
        decorator.SetOffset(new Vector3(0.0f, 4.3f, 0.0f));
        decorator.SetRotation(0.0f);
        dt.CreateObjectPos(decorator, 0, 4);

        decorator.SetRotation(180.0f);
        dt.CreateObjectPos(decorator, 0, -4);
    }
}
