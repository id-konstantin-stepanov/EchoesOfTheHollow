using UnityEngine;

[CreateAssetMenu(fileName = "PowerEnabledCondition", menuName = "Game/Conditions/Power Enabled")]
public class PowerEnabledCondition : ConditionData
{
    public override bool IsMet(PuzzleContext context)
    {
        return context.Power.IsPowered;
    }
}