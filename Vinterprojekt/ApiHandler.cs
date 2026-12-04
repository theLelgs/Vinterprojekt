using PokeApiNet;

public class ApiHandler
{
    public static PokeApiClient pokeClient = new();

    public static async Task Test()
    {    
        //Find All Pokemon
        NamedApiResourceList<PokeApiNet.Pokemon> pokemonPage = await pokeClient.GetNamedResourcePageAsync<PokeApiNet.Pokemon>(10, 0);
        List<PokeApiNet.Pokemon> pokemons = [];
        foreach(NamedApiResource<PokeApiNet.Pokemon> pokemon in pokemonPage.Results)
        {
            pokemons.Add(await pokeClient.GetResourceAsync<PokeApiNet.Pokemon>(pokemon.Name));
        }
        Console.WriteLine(pokemons.Count);
        ConvertApiPokemon(pokemons[0]);
    }
    public static async Task<Pokemon> MakePokemon(string pokemonName)
    {
        Console.WriteLine("Looking for " + pokemonName);
        PokeApiNet.Pokemon temp = await pokeClient.GetResourceAsync<PokeApiNet.Pokemon>(pokemonName);
        return ConvertApiPokemon(temp);
    }
    public static Pokemon ConvertApiPokemon(PokeApiNet.Pokemon apiPokemon)
    {
        Pokemon output = new();
        foreach (PokemonStat stat in apiPokemon.Stats)
        {
            if (stat.Stat.Name=="attack")
            {
                output.Attack=stat.BaseStat;
            }
            else if (stat.Stat.Name=="defense")
            {
                output.Defense=stat.BaseStat;
            }
            else if (stat.Stat.Name=="speed")
            {
                output.Speed=stat.BaseStat;
            }
            else if (stat.Stat.Name=="hp")
            {
                output.HP=stat.BaseStat;
            }
            else if (stat.Stat.Name=="special-attack")
            {
                output.SpecialAttack=stat.BaseStat;
            }
            else if (stat.Stat.Name=="special-defense")
            {
                output.SpecialDefense=stat.BaseStat;
            }
        }


        List<string> types = [];
        foreach (PokemonType type in apiPokemon.Types)
        {
            types.Add(type.Type.Name);
        }
        output.Types=types.ToArray();

        foreach(PokemonMove move in apiPokemon.Moves)
        {
            PokeApiNet.Move ToAdd = GetMove(move).Result;
            if (ToAdd.Generation.Name=="generation-i")
            {
                output.Moves.Add(ConvertApiMove(GetMove(move).Result));    
            }

        }
       

        output.Name = string.Create(apiPokemon.Name.Length, apiPokemon.Name, static (chars, str) => { chars[0] = char.ToUpperInvariant(str[0]); str.AsSpan(1).CopyTo(chars[1..]); }); //COPIED FROM https://code-maze.com/csharp-first-letter-upper-case/, I COULDN'T FIND A WAY TO DO THIS MYSELF EVEN THOUGH THERE DEF IS AN EASIER ONE
        
        return output;
    }
    static Move ConvertApiMove(PokeApiNet.Move move)
    {
        Move output = new()
        {
            Name=move.Name,
            Type=move.Type.Name,
            MaxPP=move.Pp.Value,
            PP=move.Pp.Value
        };
        if (move.Power!=null)
        {
            output.Power=move.Power.Value;
        }
        else
        {
            move.Power=0;
        }
        output.MoveVariant=move.DamageClass.Name;

        return output;
    }
    static public async Task<float> EfficiencyAPI(string type, Pokemon target)
    {
        float BaseMult = 1;
        PokeApiNet.Type MoveType = await pokeClient.GetResourceAsync<PokeApiNet.Type>(type);
        foreach (string Type in target.Types)
        {
            foreach (NamedApiResource<PokeApiNet.Type> type1 in MoveType.DamageRelations.NoDamageTo)
            {
                if (type1.Name==Type)
                {
                    BaseMult*=0;
                }
            }
            foreach (NamedApiResource<PokeApiNet.Type> type1 in MoveType.DamageRelations.HalfDamageTo)
            {
                if (type1.Name==Type)
                {
                    BaseMult*=0.5f;
                }
            }
            foreach (NamedApiResource<PokeApiNet.Type> type1 in MoveType.DamageRelations.DoubleDamageTo)
            {
                if (type1.Name==Type)
                {
                    BaseMult*=2;
                }
            }
        }
        Console.WriteLine(BaseMult);
        return BaseMult;
    }
    static public async Task<PokeApiNet.Move> GetMove(PokemonMove move)
    {
        return await pokeClient.GetResourceAsync<PokeApiNet.Move>(move.Move.Name);
    }
}