using GAHB;
using UnityEngine;

public class TileFloorCntrl : MonoBehaviour
{
    [SerializeField] private ApprenticeAwakeningSO awakeningSO;

    private Decorator decorator = null;

    private DecoratorTemplate dt = null;

    void Start()
    {
        dt = new DecoratorTemplate(gameObject);

        decorator = new MultiPrefabDecorator(awakeningSO.thicketList, 0, 0, 10, 2.0f);

        dt.CreateObject(decorator);
    }
}
