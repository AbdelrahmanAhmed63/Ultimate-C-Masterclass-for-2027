var random = new Random();
var dice = new Dice(random);
var guessingGame = new GuessingGame(dice);

bool xxx = guessingGame.Play();

Console.ReadKey();