using GAHB;
using UnityEngine;

public class Platform_NE : MonoBehaviour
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
        dt.CreateBoard(decorator, -1, 4, 3, 3)
        .CreateBoard(decorator, -1, 1, 3, 3)
        .CreateBoard(decorator, 2, 1, 3, 3);

        decorator = new PrefabDecorator(tileEdgeFloorPrefab);
        decorator.SetRoationStep(90.0f, 4);
        dt.CreateRowObject(decorator, 7, -2, 4)
        .CreateRowObject(decorator, 3, 2, 4)
        .CreateColObject(decorator, 2, 3, 2)
        .CreateColObject(decorator, 6, -1, -2)
        ;
    }
}
