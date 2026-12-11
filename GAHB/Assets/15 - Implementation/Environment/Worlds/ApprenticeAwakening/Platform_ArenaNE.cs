using GAHB;
using UnityEngine;

public class Platform_ArenaNE : MonoBehaviour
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
        decorator.SetOffset(new Vector3(0.0f, 4.3f, 0.0f));
        decorator.SetRoationStep(90.0f, 4);
        dt.CreateBoard(decorator, -3, 3, 7, 7);

        decorator = new PrefabDecorator(tileStairsFloorPrefab);
        decorator.SetOffset(new Vector3(0.0f, 4.3f, 0.0f));
        decorator.SetRotation(0.0f);
        dt.CreateObjectPos(decorator, 0, 4);

        decorator.SetRotation(90.0f);
        dt.CreateObjectPos(decorator, 4, 0);
    }
}
