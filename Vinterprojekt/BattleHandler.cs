public class BattleHandler
{
    public static void StartBattle(List<Pokemon> playerTeam, List<Pokemon> trainerTeam)
    {
        Pokemon PlayerOnFieldPokemon = playerTeam[0];
        Pokemon TrainerOnFieldPokemon = trainerTeam[0];
        TrainerOnFieldPokemon.GetMoveInfo();
        int Turncount=0;
        while(true)
        {
            Turncount++;
            Console.WriteLine("Turn: " + Turncount);

            if(PlayerOnFieldPokemon.Speed>TrainerOnFieldPokemon.Speed||(PlayerOnFieldPokemon.Speed==TrainerOnFieldPokemon.Speed&&Random.Shared.Next(2)==0))
            {
                PlayerTurn(PlayerOnFieldPokemon, TrainerOnFieldPokemon);
                if(BattleEnded(PlayerOnFieldPokemon, TrainerOnFieldPokemon)) break;
                // Console.WriteLine("AI turn!");
                // AITurn(PlayerOnFieldPokemon, TrainerOnFieldPokemon);
            }
            else
            {
                // Console.WriteLine("AI turn!");
                // AITurn(PlayerOnFieldPokemon, TrainerOnFieldPokemon);
                if(BattleEnded(PlayerOnFieldPokemon, TrainerOnFieldPokemon)) break;
                PlayerTurn(PlayerOnFieldPokemon, TrainerOnFieldPokemon);
            }
        }
    }
    static void PlayerTurn(Pokemon playerPokemon, Pokemon trainerPokemon)
    {
        Console.WriteLine("Player pokemon: ");
        playerPokemon.GetInfo();
        Console.WriteLine("Player turn!\nAvailable moves:");
        Dictionary<Move, Action> moves = [];
        foreach (Move move in playerPokemon.Moves)
        {
            if (move.PP!=0)
            {    
                Console.WriteLine(move.Name);
                moves[move] = () => playerPokemon.UseMove(move, trainerPokemon);
            }
        }
        string input = Console.ReadLine().ToLower();
        Move MoveFound = null;
        while (MoveFound==null)
        {
            foreach (Move move in moves.Keys)
            {
                if (move.Name.ToLower()==input)
                {
                    MoveFound=move;
                    break;
                }
            }
            if (MoveFound==null)
            {
                input=Console.ReadLine().ToLower();
            }
        }
        moves[MoveFound]();
    }
    static void AITurn(Pokemon playerPokemon, Pokemon trainerPokemon)
    {
        Console.WriteLine("Trainer pokemon: ");
        trainerPokemon.GetInfo();
        List<Move> AvailableMoves = HasPP(trainerPokemon);
        if(AvailableMoves.Count!=0)
        {
            trainerPokemon.UseMove(AvailableMoves[Random.Shared.Next(AvailableMoves.Count)], playerPokemon);
        }
        else
        {
            Move struggle = new()
            {
                Type="Normal",
                Power=50,
                Name="Struggle"
            };
            trainerPokemon.UseMove(struggle, playerPokemon);
        }
    }
    static bool BattleEnded(Pokemon playerPokemon, Pokemon trainerPokemon)
    {
        if (playerPokemon.HP==0||trainerPokemon.HP==0)
        {
            return true;
        }
        return false;
    }
    static List<Move> HasPP(Pokemon pokemon)
    {
        List<Move> templist = [];
        foreach(Move move in pokemon.Moves)
        {
            if (move.PP!=0)
            {
                templist.Add(move);
            }
        }
        return templist;
    }
}