using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(CircleCollider2D))]
public class TargetDetector : MonoBehaviour
{
    private readonly List<Character> targets = new();

    public IReadOnlyList<Character> Targets => targets;

    private Character self;

    private void Awake()
    {
        self = GetComponent<Character>();

        CircleCollider2D circle = GetComponent<CircleCollider2D>();
        circle.isTrigger = true;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        Character character = other.GetComponent<Character>();

        if (character == null)
            return;

        if (character == self)
            return;

        if (!targets.Contains(character))
            targets.Add(character);
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        Character character = other.GetComponent<Character>();

        if (character == null)
            return;

        targets.Remove(character);
    }
}