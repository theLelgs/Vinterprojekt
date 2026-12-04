public class Move
{
    public Move()
    {
        PP=MaxPP;
    }
    public required string Name;
    public string Type;
    public int? Power;
    public int MaxPP;
    int _PP;
    public int PP 
    { 
        get
        {
            return _PP;
        }
        set
        {
            _PP=Math.Clamp(0, value, MaxPP);
        } 
    }
    public string MoveVariant;
}