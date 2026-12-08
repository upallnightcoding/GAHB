using GAHB;
using UnityEngine;

public class Platform_Arena : MonoBehaviour
{
    [SerializeField] private GameObject tileFloorPrefab;

    private Decorator decorator = null;

    private DecoratorTemplate dt = null;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        dt = new DecoratorTemplate(gameObject);

        decorator = new PrefabDecorator(tileFloorPrefab);
        decorator.SetRoationStep(90.0f, 4);

        dt.CreateBoard(decorator, -4, 4, 9, 9);
    }
}
