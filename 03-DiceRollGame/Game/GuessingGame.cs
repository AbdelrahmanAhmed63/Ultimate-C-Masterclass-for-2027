using _03_DiceRollGame.Game.Enums;
using _03_DiceRollGame.UserCommunication;

namespace _03_DiceRollGame.Game;

public class GuessingGame
{
    private readonly Dice _dice;
    private const int InitialTries = 3;

    public GuessingGame(Dice dice)
    {
        _dice = dice;
    }

    public GameResult Play()
    {
        var diceRollResult = _dice.Roll();
        Console.WriteLine(
            $"Dice rolled. Guess what number it shows in {InitialTries} tries.");

        var triesLeft = InitialTries;
        while (triesLeft > 0)
        {
            var userGuess = ConsoleReader.ReadInteger("Enter a number:");
            if (userGuess == diceRollResult)
            {
                return GameResult.Victory;
            }
            Console.WriteLine("Wrong number");
            --triesLeft;
        }
        return GameResult.Loss;
    }

    public static void PrintResult(GameResult gameResult)
    {
        string message = gameResult == GameResult.Victory
            ? "You win!"
            : "You loss :(";

        Console.WriteLine(message);
    }
}