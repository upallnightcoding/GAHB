using GAHB;
using UnityEngine;

public class Platform_Finish : MonoBehaviour
{
    [SerializeField] private GameObject tileFloorPrefab;

    private Decorator decorator = null;

    private DecoratorTemplate dt = null;

    void Start()
    {
        dt = new DecoratorTemplate(gameObject);

        decorator = new PrefabDecorator(tileFloorPrefab);
        decorator.SetRoationStep(90.0f, 4);
        dt.CreateBoard(decorator, -2, 2, 5, 5);
        dt.CreateBoard(decorator, -2, 4, 5, 2);
    }
}
