using UnityEngine;

[CreateAssetMenu(fileName = "HasItemCondition", menuName = "Game/Conditions/Has Item")]
public class HasItemCondition : ConditionData
{
    [SerializeField] private string _itemId;
    [SerializeField] private bool _consumeOnUse;

    public override bool IsMet(PuzzleContext context)
    {
        bool exists = context.Inventory.Contains(_itemId);

        if (!exists)
        {
            return false;
        }
        if (_consumeOnUse)
        {
            context.Inventory.Remove(_itemId);
        }

        return true;
    }
}