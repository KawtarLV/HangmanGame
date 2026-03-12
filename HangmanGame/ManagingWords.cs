using System;
namespace HangmanGame
{
    using System;
    using System.Collections.Generic;

    namespace HangmanGame
    {


        public class ManagingWords
        {
            public int Attempts = 8; // Number of attempts allowed
            private string RandomWord { get;}
            private char[] WordAsDots; // Represents the word with dots
            private bool IsWordGuessed => new string(WordAsDots) == RandomWord;
            private HashSet<char> CorrectGuessedLetters; // Store correct guesses
            private HashSet<char> IncorrectGuessedLetters; // Store incorrect guesses
            public bool GameOver = false;

            public ManagingWords()
            {
                RandomWord = GetRandomWord();
                WordAsDots = new string('.', RandomWord.Length).ToCharArray(); // Initialize dots
                CorrectGuessedLetters = new HashSet<char>(); // Initialize correct guesses set
                IncorrectGuessedLetters = new HashSet<char>(); // Initialize incorrect guesses set
            }

            public string GetRandomWord()
            {
                Random random = new Random();
                Array values = Enum.GetValues(typeof(Words));
                Words randomWord = (Words)values.GetValue(random.Next(values.Length));
                return randomWord.ToString();
            }

            public void CheckingUserInput(string userInput)
            {
                if (Attempts < 1)
                { 
                    Console.WriteLine($"Too bad, you did not guess the word ({RandomWord}).");
                    return;
                }

                if (string.IsNullOrEmpty(userInput) || userInput.Length != 1)
                {
                    Console.WriteLine("Invalid input. Please enter a single letter.");
                    return;
                }

                char inputLetter = char.ToLower(userInput[0]); // Normalize to lowercase

                // Check if the letter was already guessed (correct or incorrect)
                if (CorrectGuessedLetters.Contains(inputLetter) || IncorrectGuessedLetters.Contains(inputLetter))
                {
                    Console.WriteLine($"You've already guessed the letter '{inputLetter}'. Try a different letter.");
                    return;
                }

                bool matchFound = false;

                // Check if the guessed letter matches any letter in the word
                for (int i = 0; i < RandomWord.Length; i++)
                {
                    if (char.ToLower(RandomWord[i]) == inputLetter && WordAsDots[i] == '.')
                    {
                        WordAsDots[i] = RandomWord[i]; // Replace the dot with the correct letter
                        matchFound = true;
                    }
                }

                if (matchFound)
                {
                    CorrectGuessedLetters.Add(inputLetter); // Add to correct guesses set
                    Console.WriteLine($"Correct guess! Current word: {new string(WordAsDots)}");

                    if (IsWordGuessed)
                    {
                        Console.WriteLine($"Congratulations! You've guessed the word: {RandomWord}");
                        GameOver = true;
                        return;

                    }
                }
                else
                {
                    IncorrectGuessedLetters.Add(inputLetter); // Add to incorrect guesses set
                    Attempts--; 
                    Console.WriteLine($"Wrong guess! Attempts remaining: {Attempts}");
                }
            }
        }
    }
}