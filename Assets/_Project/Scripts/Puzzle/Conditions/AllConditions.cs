using UnityEngine;

[CreateAssetMenu(fileName = "AllConditions", menuName = "Game/Conditions/All")]
public class AllConditions : ConditionData
{
    [SerializeField] private ConditionData[] _conditions;

    public override bool IsMet(PuzzleContext context)
    {
        foreach (var condition in _conditions)
        {
            if (!condition.IsMet(context))
            {
                return false;
            }
        }
        return true;
    }
}