public class Move
{
    public Move()
    {
        PP=MaxPP;
    }
    public required string Name;
    public string Type;
    public int Power;
    public int MaxPP;
    public int _PP;
    public int PP 
    { 
        get
        {
            return _PP;
        }
        set
        {
            _PP=Math.Max(0, value);
        } 
    }
    public bool IsSpecial;
}