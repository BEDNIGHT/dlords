using UnityEngine;

public class WorldItemSpawner : MonoBehaviour
{
    public static WorldItemSpawner Instance;

    [Header("Prefab предмета")]
    [SerializeField]
    private WorldItem worldItemPrefab;

    [Header("Настройки выпадения")]
    [SerializeField]
    private float dropRadius = 0.6f;

    [SerializeField]
    private float minDistance = 0.15f;

    private void Awake()
    {
        Instance = this;
    }

    public WorldItem Spawn(ItemInstance item, Vector3 centerPosition)
    {
        if (worldItemPrefab == null)
        {
            Debug.LogError("Не назначен WorldItem Prefab!");
            return null;
        }

        Vector2 offset = Random.insideUnitCircle * dropRadius;

        // Не позволяем предмету появиться почти в центре
        if (offset.magnitude < minDistance)
            offset = offset.normalized * minDistance;

        Vector3 spawnPosition = centerPosition + (Vector3)offset;

        WorldItem worldItem =
            Instantiate(worldItemPrefab, centerPosition, Quaternion.identity);

        Rigidbody2D rb = worldItem.GetComponent<Rigidbody2D>();

        if (rb != null)
        {
            rb.linearVelocity = offset * 2.5f;
        }

        worldItem.Initialize(item);

        return worldItem;
    }
}