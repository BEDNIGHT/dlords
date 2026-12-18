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

    [Header("Разлёт")]
    [SerializeField]
    private float minForce = 2f;

    [SerializeField]
    private float maxForce = 3f;

    [SerializeField]
    private float spreadAngle = 90f;

    private void Awake()
    {
        Instance = this;
    }

    // Старый метод (для совместимости)
    public WorldItem Spawn(ItemInstance item, Vector3 position)
    {
        Vector2 randomDirection = Random.insideUnitCircle.normalized;

        if (randomDirection == Vector2.zero)
            randomDirection = Vector2.right;

        return Spawn(item, position, randomDirection);
    }

    // Новый метод
    public WorldItem Spawn(
        ItemInstance item,
        Vector3 centerPosition,
        Vector2 forward)
    {
        if (worldItemPrefab == null)
        {
            Debug.LogError("Не назначен WorldItem Prefab!");
            return null;
        }

        forward.Normalize();

        float angle = Random.Range(
            -spreadAngle * 0.5f,
             spreadAngle * 0.5f);

        Vector2 direction =
            Quaternion.Euler(0, 0, angle) * forward;

        float distance =
            Random.Range(minDistance, dropRadius);

        Vector3 spawnPosition =
            centerPosition + (Vector3)(direction * distance);

        WorldItem worldItem =
            Instantiate(
                worldItemPrefab,
                spawnPosition,
                Quaternion.identity);

        Rigidbody2D rb =
            worldItem.GetComponent<Rigidbody2D>();

        if (rb != null)
        {
            rb.linearVelocity =
                direction * Random.Range(minForce, maxForce);
        }

        worldItem.Initialize(item);

        return worldItem;
    }
}