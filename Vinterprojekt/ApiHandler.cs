using System.Globalization;
using PokeApiNet;

public class ApiHandler
{
    public static PokeApiClient pokeClient = new();

    public static async Task Test()
    {    
        //Find All Pokemon
        NamedApiResourceList<PokeApiNet.Pokemon> pokemonPage = await pokeClient.GetNamedResourcePageAsync<PokeApiNet.Pokemon>(20, 0);
        List<PokeApiNet.Pokemon> pokemons = [];
        foreach(NamedApiResource<PokeApiNet.Pokemon> pokemon in pokemonPage.Results)
        {
            pokemons.Add(await pokeClient.GetResourceAsync<PokeApiNet.Pokemon>(pokemon.Name));
        }
        Console.WriteLine(pokemons.Count);
        ConvertApiPokemon(pokemons[0]);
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
        output.Name = string.Create(apiPokemon.Name.Length, apiPokemon.Name, static (chars, str) => { chars[0] = char.ToUpperInvariant(str[0]); str.AsSpan(1).CopyTo(chars[1..]); }); //COPIED FROM https://code-maze.com/csharp-first-letter-upper-case/, I COULDN'T FIND A WAY TO DO THIS MYSELF EVEN THOUGH THERE DEF IS
        return output;
    }
}