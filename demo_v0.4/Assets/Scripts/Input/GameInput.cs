using UnityEngine;
using UnityEngine.InputSystem;

public class GameInput : MonoBehaviour
{
    public static GameInput Instance { get; private set; }

    private GameInputActions actions;

    private void Awake()
    {
        if (Instance != null)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;

        actions = new GameInputActions();
    }

    private void OnEnable()
    {
        actions.Enable();
    }

    private void OnDisable()
    {
        actions.Disable();
    }

    // ----------------------------
    // Движение
    // ----------------------------

    public Vector2 Move =>
        actions.Player.Move.ReadValue<Vector2>();

    public Vector2 Look =>
        actions.Player.Look.ReadValue<Vector2>();

    // ----------------------------
    // Бой
    // ----------------------------

    public bool AttackPressed =>
        actions.Player.Attack.WasPressedThisFrame();

    public bool AttackHeld =>
        actions.Player.Attack.IsPressed();

    public bool DefendPressed =>
        actions.Player.Defend.WasPressedThisFrame();

    public bool DefendHeld =>
        actions.Player.Defend.IsPressed();

    // ----------------------------
    // Взаимодействие
    // ----------------------------

    public bool InteractPressed =>
        actions.Player.Interact.WasPressedThisFrame();

    public bool InventoryPressed =>
        actions.Player.Inventory.WasPressedThisFrame();

    public bool PausePressed =>
        actions.Player.Pause.WasPressedThisFrame();

    public bool CharacterPressed =>
        actions.Player.Character.WasPressedThisFrame();

    public bool JournalPressed =>
        actions.Player.Journal.WasPressedThisFrame();

    public bool MapPressed =>
        actions.Player.Map.WasPressedThisFrame();

    // ----------------------------
    // Быстрые слоты
    // ----------------------------

    public bool QuickSlotPressed(int slot)
    {
        switch (slot)
        {
            case 1: return actions.Player.QuickSlot1.WasPressedThisFrame();
            case 2: return actions.Player.QuickSlot2.WasPressedThisFrame();
            case 3: return actions.Player.QuickSlot3.WasPressedThisFrame();
            case 4: return actions.Player.QuickSlot4.WasPressedThisFrame();
            case 5: return actions.Player.QuickSlot5.WasPressedThisFrame();
            case 6: return actions.Player.QuickSlot6.WasPressedThisFrame();
            case 7: return actions.Player.QuickSlot7.WasPressedThisFrame();
            case 8: return actions.Player.QuickSlot8.WasPressedThisFrame();
            default: return false;
        }
    }

    // ----------------------------
    // UI
    // ----------------------------

    public Vector2 UINavigate =>
        actions.UI.Navigate.ReadValue<Vector2>();

    public bool UISubmit =>
        actions.UI.Submit.WasPressedThisFrame();

    public bool UICancel =>
        actions.UI.Cancel.WasPressedThisFrame();

    public bool UIClick =>
        actions.UI.Click.WasPressedThisFrame();

    public Vector2 UIPoint =>
        actions.UI.Point.ReadValue<Vector2>();

    public Vector2 UIScroll =>
        actions.UI.Scroll.ReadValue<Vector2>();

    public bool UISecondClick =>
        actions.UI.SecondClick.WasPressedThisFrame();

    public Vector2 MouseWorldPosition
    {
        get
        {
            Vector3 pos = Camera.main.ScreenToWorldPoint(Look);
            pos.z = 0;
            return pos;
        }
    }

    public Vector2 GetAimDirection(Vector2 fromPosition)
    {
        return (MouseWorldPosition - fromPosition).normalized;
    }

    private void Update()
    {
        if (AttackPressed)
            Debug.Log("Attack");

        if (InteractPressed)
            Debug.Log("Interact");

        if (InventoryPressed)
            Debug.Log("Inventory");
    }
}
