//General notes: 
//Going to read pokemons stats/moves learned from textfile/database
//Raylib to visualise the game

using PokeApiNet;

// await ApiHandler.Test();





StatboostMove TestMove = new(){
    Power=0,
    StatboostPairings=new Dictionary<string, int>(){{"attack", 1}},
    MaxPP=2,
    PP=2,
    Name="Stat Boost"
};
Move AttackMove = new(){
    Power=10,
    Type="Normal",
    MaxPP=10,
    PP=10,
    Name="Scratch"
};
// Pokemon test = new(){
//     Moves=[TestMove, AttackMove],
//     Types= ["Normal"]
// };

// List<Pokemon> playerTeam = [test];


List<Pokemon> playerTeam = [ApiHandler.MakePokemon("pikachu").Result];
await ApiHandler.EfficiencyAPI("ground", playerTeam[0]);
Console.WriteLine("Test!");
Pokemon test2 = new()
{
    Moves=[TestMove, AttackMove],
    Types=["Normal"]
};
List<Pokemon> trainerTeam = [test2];
BattleHandler.StartBattle(playerTeam, playerTeam);
Console.ReadLine();

