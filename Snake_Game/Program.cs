using snakes_ladders_logic;

public class Program
{
    static void Main()
    {
        GameLogic.LoadBoardConfig("boardconfig.json");

        int player1Position = 0;
        int player2Position = 0;

        Console.WriteLine("Starting Snakes and Ladders Game!\n");

        while (true)
        {
            int roll = GetValidDiceRoll("Player 1");
            player1Position = GameLogic.MovePlayer(player1Position, roll, out string msg1);
            Console.WriteLine($"Player 1 rolled {roll} -> Position {player1Position} {msg1}");

            if (player1Position == 100)
            {
                Console.WriteLine("Player 1 wins!");
                break;
            }

            int roll2 = GetValidDiceRoll("Player 2");
            player2Position = GameLogic.MovePlayer(player2Position, roll2, out string msg2);
            Console.WriteLine($"Player 2 rolled {roll2} -> Position {player2Position} {msg2}");
            if (player2Position == 100)
            {
                Console.WriteLine("Player 2 wins!");
                break;
            }
        }

        Console.WriteLine("\n Final Positions:");
        Console.WriteLine($"Player 1: {player1Position}");
        Console.WriteLine($"Player 2: {player2Position}");
    }

    static int GetValidDiceRoll(string playerName)
    {
        while (true)
        {
            Console.Write($"{playerName}, enter your dice roll (1-6): ");
            string input = Console.ReadLine();

            if (int.TryParse(input, out int roll) && roll >= 1 && roll <= 6)
            {
                return roll;
            }

            Console.WriteLine("Invalid input! Please enter a number from 1 to 6.");
        }
    }
}
