using GAHB;
using UnityEngine;

public class Platform_NE : MonoBehaviour
{
    [SerializeField] private GameObject tileFloorPrefab;

    private Decorator decorator = null;

    private DecoratorTemplate dt = null;

    void Start()
    {
        dt = new DecoratorTemplate(gameObject);

        decorator = new PrefabDecorator(tileFloorPrefab);
        decorator.SetRoationStep(90.0f, 4);

        dt.CreateBoard(decorator, -2, 4, 5, 2)
        .CreateBoard(decorator, -2, 2, 5, 5)
        .CreateBoard(decorator, 3, 2, 2, 5)
        ;
    }
}
