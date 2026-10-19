public class PuzzleConditionChecker
{
    private readonly PuzzleContext _context;

    public PuzzleConditionChecker(PuzzleContext context)
    {
        _context = context;
    }

    public bool Check(ConditionData condition)
    {
        return condition.IsMet(_context);
    }
}