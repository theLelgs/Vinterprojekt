public class Pokemon
{
    public static TypeHandler typeHandler = new();
    public List<Move> Moves = [];
    public string[] Types;
    public string Name;
    float _maxHP = 100;
    float _hp = 100;
    float _speed = 100;
    float _defense = 100;
    float _attack = 100;
    float _specialDefense = 100;
    float _specialAttack = 100;
    public float HP
    {
        get
        {
            return _hp;
        }
        set
        {
            _hp=MathF.Max(0, MathF.Min(value, _maxHP)); // 0 <= HP <= MaxHP
        }
    }
    public float Speed 
    {
        get
        {
            if (StatBoosts.TryGetValue("speed", out float x))
            {    
                return _speed* GetStatBoost((int)x);
            }
            else
            {
                return _speed;
            }
        }
        set
        {
            _speed=value;
        } 
    }
    public float Defense 
    {
        get
        {
            if (StatBoosts.TryGetValue("defense", out float x))
            {    
                return _defense* GetStatBoost((int)x);
            }
            else
            {
                return _defense;
            }
        }
        set
        {
            _defense=value;
        } 
    }
    public float Attack 
    {
        get
        {
            if (StatBoosts.TryGetValue("attack", out float x))
            {    
                return _attack* GetStatBoost((int)x);
            }
            else
            {
                return _attack;
            }
        }
        set
        {
            _attack=value;
        }
    }
    public float SpecialDefense 
    {
        get
        {
            if (StatBoosts.TryGetValue("specialdefense", out float x))
            {    
                return _specialDefense* GetStatBoost((int)x);
            }
            else
            {
                return _specialDefense;
            }        }
        set
        {
            _specialDefense=value;
        }
    }
    public float SpecialAttack 
    {
        get
        {
            if (StatBoosts.TryGetValue("specialattack", out float x))
            {    
                return _specialAttack* GetStatBoost((int)x);
            }
            else
            {
                return _specialAttack;
            }
        }
        set
        {
            _specialAttack=value;
        }
    }
    
    public Dictionary<string, float> StatBoosts = [];
    static float CalculateDMG(Move move, Pokemon attacker, Pokemon target)
    {
        float DmgToDeal = 0;
        if(move.MoveVariant=="special") DmgToDeal= (float)(move.Power*attacker.SpecialAttack/target.SpecialDefense); else if(move.MoveVariant=="physical") DmgToDeal= (float)(move.Power*attacker.Attack/target.Defense);
        DmgToDeal*= ApiHandler.EfficiencyAPI(move.Type, target).Result;
                // DmgToDeal*= CalculateTypeBonus(target, move);
        Console.WriteLine(DmgToDeal);
        return DmgToDeal;
    }
    public void UseMove(Move move, Pokemon target)
    {
        if(move.Power!=0)
        {
            target.HP-= CalculateDMG(move, this, target);
        }
        else if(move.GetType().ToString()=="StatboostMove")
        {
            StatboostMove temp = (StatboostMove)move;
            Console.WriteLine("STATBOOSTMOVE");   
            foreach (string stat in temp.StatboostPairings.Keys)
            {
                Console.WriteLine("Adding " + stat);
                if (!StatBoosts.TryAdd(stat, temp.StatboostPairings[stat]))
                {
                    StatBoosts[stat]+=temp.StatboostPairings[stat];
                }
            }            
        }
        else
        {
            Console.WriteLine("Output = "+move.GetType().ToString());
        }
        move.PP--;
    }
    static float GetStatBoost(int boostIndex)
    {
        float[] StatModifiers = [1f/4, 2f/7, 1f/3, 2f/5, 1f/2, 2f/3, 1f, 3f/2, 2f, 5f/2, 3f, 7f/2, 4f];
        float Modifier = StatModifiers[Math.Clamp(boostIndex,-6,6)+6];
        return Modifier;
    }
    public void GetInfo()
    {
        Console.WriteLine($"MaxHP: {_maxHP}");
        Console.WriteLine($"HP: {HP}");
        Console.WriteLine($"Speed: {Speed}");
        Console.WriteLine($"Attack: {Attack}");
        Console.WriteLine($"Defense: {Defense}");
        Console.WriteLine($"Special Attack: {SpecialAttack}");
        Console.WriteLine($"Special Defense: {SpecialDefense}\n");
        Console.WriteLine("Moves: \n");
        Console.WriteLine("Types: ");
        foreach (string type in Types)
        {
            Console.WriteLine(type);
        }
        
    }
    static float CalculateTypeBonus(Pokemon target, Move move)
    {
        float BaseMult = 1;
        foreach (string type in target.Types)
        {
            BaseMult *= typeHandler.TypeEfficiency[typeHandler.Parse(type), typeHandler.Parse(move.Type)];
        }
        Console.WriteLine("Effectiveness: " + BaseMult);
        return BaseMult;
    }
    public void GetMoveInfo()
    {
        foreach(Move move in Moves)
        {
            Console.WriteLine(move.Name+":");
            Console.WriteLine($"Power: {move.Power}");
            Console.WriteLine($"MaxPP: {move.MaxPP}");
            Console.WriteLine($"PP: {move.PP}");
            Console.WriteLine($"Type: {move.Type}");
            Console.WriteLine($"IsSpecial: {move.MoveVariant}\n");
        }
    }
}
