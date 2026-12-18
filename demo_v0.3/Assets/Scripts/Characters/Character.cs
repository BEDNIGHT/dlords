using UnityEngine;

[DisallowMultipleComponent]
public class Character : MonoBehaviour
{
    [Header("Основное")]
    [SerializeField] private string characterName = "Unknown";

    [Header("Компоненты")]
    [SerializeField] private Health health;
    [SerializeField] private CharacterStats stats;
    [SerializeField] private Inventory inventory;
    [SerializeField] private Equipment equipment;

    public string CharacterName
    {
        get => characterName;
        set => characterName = value;
    }

    public Health Health => health;
    public CharacterStats Stats => stats;
    public Inventory Inventory => inventory;
    public Equipment Equipment => equipment;

    private void Awake()
    {
        if (health == null)
            health = GetComponent<Health>();

        if (stats == null)
            stats = GetComponent<CharacterStats>();

        if (inventory == null)
            inventory = GetComponent<Inventory>();

        if (equipment == null)
            equipment = GetComponent<Equipment>();
    }
}