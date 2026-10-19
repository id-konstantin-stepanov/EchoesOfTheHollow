using UnityEngine;

public abstract class ConditionData : ScriptableObject
{
    public abstract bool IsMet(PuzzleContext context);
}