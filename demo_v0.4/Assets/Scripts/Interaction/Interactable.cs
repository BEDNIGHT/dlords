using UnityEngine;

[RequireComponent(typeof(Collider2D))]
public abstract class Interactable : MonoBehaviour, IInteractable
{
    [SerializeField]
    private int priority = 0;

    public int Priority => priority;

    public Transform InteractionTransform => transform;

    public abstract void Interact(Character interactor);

    private void OnTriggerEnter2D(Collider2D other)
    {
        PlayerInteractor interactor =
            other.GetComponent<PlayerInteractor>();

        if (interactor != null)
            interactor.Register(this);
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        PlayerInteractor interactor =
            other.GetComponent<PlayerInteractor>();

        if (interactor != null)
            interactor.Unregister(this);
    }
}