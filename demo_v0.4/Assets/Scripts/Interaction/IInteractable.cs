using UnityEngine;

public interface IInteractable
{
    int Priority { get; }

    Transform InteractionTransform { get; }

    void Interact(Character interactor);
}