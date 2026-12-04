using PokeApiNet;

public class TypeHandler
{
    public enum Type
    {
        normal = 0,
        fire = 1,
        water = 2,
        electric = 3,
        grass = 4,
        ice = 5,
        fighting = 6,
        poison = 7,
        ground = 8,
        flying = 9,
        psychic = 10,
        bug = 11,
        rock = 12,
        ghost = 13, 
        dragon = 14,
        dark = 15, 
        steel = 16,
        fairy = 17
    }
    public int Parse(string type)
    {
        if (Enum.TryParse(type, out Type x))
        {
            return (int)x;
        }
        else
        {
            return -1;
        }
    }
    //TEMPORARY; SWAP TO POKEAPI.CO LATER
    public float[,] TypeEfficiency = {
        // {X = Attacker, Y = Defender}
        {1f, 1f, 1f, 1f, 1f, 1f, 2, 1f, 1f, 1f, 1f, 1f, 1f, 0, 1f, 1f, 1f, 1f}, //Normal Defender 
        {1f, 1f/2, 2f, 1f, 1f/2, 1f/2, 1f, 1f, 2f, 1f, 1f, 1f/2, 2f, 1f, 1f, 1f, 1/2f, 1/2f}, //Fire Defender
        {1f, 1f/2, 1f/2, 2f, 2f, 1f/2, 1f, 1f, 1f, 1f, 1f, 1f, 1f, 1f, 1f, 1f, 1f/2, 1f}, //Water Defender
        {1f, 1f, 1f, 1f/2, 1f, 1f, 1f, 1f, 2f, 1f/2, 1f, 1f, 1f, 1f, 1f, 1f, 1f/2, 1f}, //Electric Defender
        {1f, 2f, 1f/2, 1f/2, 1f/2, 2f, 1f, 2f, 1f/2, 2f, 1f, 2f, 1f, 1f, 1f, 1f, 1f, 1f}, //Grass Defender
        {1f, 2f, 1f, 1f, 1f, 1f/2, 2f, 1f, 1f, 1f, 1f, 1f, 2f, 1f, 1f, 1f, 2f, 1f}, //Ice Defender
        {1f, 1f, 1f, 1f, 1f, 1f, 1f, 1f, 1f, 2f, 2f, 1f/2, 1f/2, 1f, 1f, 1f/2, 1f, 2f}, //Fighting Defender
        {1f, 1f, 1f, 1f, 1f/2, 1f, 1f/2, 1f/2, 2f, 1f, 2f, 1f/2, 1f, 1f, 1f, 1f, 1f, 1f/2}, //Poison Defender
        {1f, 1f, 2f, 0f, 2f, 2f, 1f, 1f/2, 1f, 1f, 1f, 1f, 1f/2, 1f, 1f, 1f, 1f, 1f}, //Ground Defender
        {1f, 1f, 1f, 2f, 1f/2, 2f, 1f/2, 1f, 0f, 1f, 1f, 1f/2, 2f, 1f, 1f, 1f, 1f, 1f}, //Flying Defender
        {1f, 1f, 1f, 1f, 1f, 1f, 1f/2, 1f, 1f, 1f, 1f/2, 2f, 1f, 2f, 1f, 2f, 1f, 1f}, //Psychic Defender
        {1f, 2f, 1f, 1f, 1f/2, 1f, 1f/2, 1f, 1f/2, 2f, 1f, 1f, 2f, 1f, 1f, 1f, 1f, 1f}, //Bug Defender
        {1f/2, 1f/2, 2f, 1f, 2f, 1f, 2f, 1f/2, 2f, 1f/2, 1f, 1f, 1f, 1f, 1f, 1f, 2f, 1f}, //Rock Defender
        {0f, 1f, 1f, 1f, 1f, 1f, 0f, 1f/2, 1f, 1f, 1f, 1f/2, 1f, 2f, 1f, 2f, 1f, 1f}, //Ghost Defender
        {1f, 1f/2, 1f/2, 1f/2, 1f/2, 2f, 1f, 1f, 1f, 1f, 1f, 1f, 1f, 1f, 2f, 1f, 1f, 2f}, //Dragon Defender
        {1f, 1f, 1f, 1f, 1f, 1f, 2f, 1f, 1f, 1f, 0f, 2f, 1f, 1f/2, 1f, 1f/2, 1f, 2f}, //Dark Defender
        {1f/2, 2f, 1f, 1f, 1f/2, 1f/2, 2f, 0f, 2f, 1f/2, 1f/2, 1f/2, 1f/2, 1f, 1f/2, 1f, 1f/2, 1f/2}, //Steel Defender
        {1f, 1f, 1f, 1f, 1f, 1f, 1f/2, 2f, 1f, 1f, 1f, 1f/2, 1f, 1f, 0f, 1f/2, 2f, 1f,} //Fairy Defender
        };
    
}