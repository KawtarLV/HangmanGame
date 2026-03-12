using HangmanGame.HangmanGame;

namespace HangmanGame;

class Program
{
    static void Main(string[] args)
    {
        Program program = new Program();
        program.Start();
    }

    void Start()
    {
        ManagingWords managingWords = new ManagingWords();
        Console.WriteLine($"Word to guess: {new string('.', managingWords.GetRandomWord().Length)}");

        //sue switch to make to ask for replying the game.

        while (managingWords.Attempts > 0)
        {
            Console.Write("Enter a letter: ");
            string userInput = Console.ReadLine();
            managingWords.CheckingUserInput(userInput);

            if (managingWords.Attempts <= 0 || managingWords.GameOver)
            {
                Console.WriteLine("Game Over!");
                break;
            }
        }
        Console.ReadKey();
    }

}