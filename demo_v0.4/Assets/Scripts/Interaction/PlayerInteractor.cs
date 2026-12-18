using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(Character))]
public class PlayerInteractor : MonoBehaviour
{
    private Character character;

    private readonly List<IInteractable> interactables = new();

    private void Awake()
    {
        character = GetComponent<Character>();
    }

    private void Update()
    {
        if (!GameInput.Instance.InteractPressed)
            return;

        IInteractable target = GetBestInteractable();

        if (target == null)
            return;

        target.Interact(character);
    }

    private IInteractable GetBestInteractable()
    {
        IInteractable best = null;

        float bestDistance = float.MaxValue;
        int bestPriority = int.MinValue;

        foreach (IInteractable interactable in interactables)
        {
            if (interactable == null)
                continue;

            float distance = Vector2.Distance(
                transform.position,
                interactable.InteractionTransform.position);

            if (interactable.Priority > bestPriority)
            {
                bestPriority = interactable.Priority;
                bestDistance = distance;
                best = interactable;
            }
            else if (interactable.Priority == bestPriority &&
                     distance < bestDistance)
            {
                bestDistance = distance;
                best = interactable;
            }
        }

        return best;
    }

    public void Register(IInteractable interactable)
    {
        if (!interactables.Contains(interactable))
            interactables.Add(interactable);
    }

    public void Unregister(IInteractable interactable)
    {
        interactables.Remove(interactable);
    }
}