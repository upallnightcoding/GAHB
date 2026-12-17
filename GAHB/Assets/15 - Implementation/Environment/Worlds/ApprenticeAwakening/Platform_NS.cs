using GAHB;
using UnityEngine;

public class Platform_NS : MonoBehaviour
{
    [SerializeField] private GameObject tileFloorPrefab;
    [SerializeField] private GameObject tileEdgeFloorPrefab;

    private Decorator decorator = null;

    private DecoratorTemplate dt = null;

    void Start()
    {
        dt = new DecoratorTemplate(gameObject);

        decorator = new PrefabDecorator(tileFloorPrefab);
        decorator.SetRoationStep(90.0f, 4);
        //dt.CreateBoard(decorator, -1, 4, 3, 9);
        dt.CreateBoard(decorator, 0, 4, 1, 9);

        decorator = new PrefabDecorator(tileEdgeFloorPrefab);
        decorator.SetRoationStep(90.0f, 4);
        //dt.CreateRowObject(decorator, 9, -2, 4);
        //dt.CreateRowObject(decorator, 9, 2, 4);
        dt.CreateRowObject(decorator, 9, -1, 4);
        dt.CreateRowObject(decorator, 9, 1, 4);
    }
}
