using GAHB;
using UnityEngine;

public class TileEdgeFloorCntrl : MonoBehaviour
{
    [SerializeField] private ApprenticeAwakeningSO awakeningSO;

    private Decorator decorator = null;

    private DecoratorTemplate dt = null;

    void Start()
    {
        dt = new DecoratorTemplate(gameObject);

        decorator = new MultiPrefabDecorator(awakeningSO.thicketList, 0, 0, 10, 2.0f);
        decorator.SetRoationStep(1.0f, 360);
        decorator.SetScale(0.5f, 1.0f);
        dt.CreateObject(decorator);

        decorator = new MultiPrefabDecorator(awakeningSO.largeThicketList, 0, 0, 10, 2.0f);
        decorator.SetRoationStep(1.0f, 360);
        decorator.SetScale(0.5f, 1.0f);
        dt.CreateObject(decorator);
    }
}
