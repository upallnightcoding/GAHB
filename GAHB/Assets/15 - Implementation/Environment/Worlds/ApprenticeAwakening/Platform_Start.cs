using GAHB;
using UnityEngine;

public class Platform_Start : MonoBehaviour
{
    [SerializeField] private GameObject tileFloorPrefab;
    [SerializeField] private GameObject playerPrefab;

    private Decorator decorator = null;

    private DecoratorTemplate dt = null;

    void Start()
    {
        dt = new DecoratorTemplate(gameObject);

        decorator = new PrefabDecorator(tileFloorPrefab);
        decorator.SetRoationStep(90.0f, 4);
        dt.CreateBoard(decorator, -2, 2, 5, 5);
        dt.CreateObjectPos(decorator, 0, 3);
        dt.CreateObjectPos(decorator, 0, 4);

        decorator = new PlayerDecorator(playerPrefab);
        dt.CreateObjectPos(decorator, 0, 0);
    }
}

public class PlayerDecorator : Decorator
{
    private GameObject playerPrefab;

    public PlayerDecorator(GameObject playerPrefab)
    {
        this.playerPrefab = playerPrefab;
    }

    public override void SetGameObject(GameObject player)
    {
        Camera.main.GetComponent<TopDownCameraCntrl>().SetTarget(player.transform);
    }

    public override GameObject GetPrefab()
    {
        return (playerPrefab);
    }
}
