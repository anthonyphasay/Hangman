using System;
using System.Diagnostics.Tracing;
using System.Reflection.Metadata.Ecma335;

namespace Hangman
{

    public class  Word()
    {
        string[] word = { "Hello", "World", "Hangman", "Programming" };
        
        public string giveUserWord()
        {
            Random randomIndexNumber = new Random();
            string userWord = word[randomIndexNumber.Next(word.Length)];
            return userWord.ToLower();
        }

        public int Count() {
            return word.Length;
        }
    }

    public class Guess() {
        Word words = new Word();

        int numberOfGuesses = 10;

        public int GuessCount()
        {
            return numberOfGuesses;
        }

        public string playerGuess() {
            string? guess;
            try {
                Console.Write("Enter a letter: ");
                guess = Console.ReadLine();
                return guess;
            } catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
            return string.Empty;
        }
    }

    public class Name() {

        string? userName;

        public string UserName() {
            
            Console.Write("Please enter your name: ");
            userName = Console.ReadLine();
            return userName;
        }
    }

    class Program()
    {
        public static void Main()
        {
            Word userWord = new Word();
            Guess numberOfGuess = new Guess();
            Guess playerGuessing = new Guess();
            Name user = new Name();

            int guessDone = 0;
            string correctWord = userWord.giveUserWord();
            List<string> playerGuesses = [];


            Console.WriteLine($"Hello, {user.UserName()} \n");
            Console.WriteLine($"This is the word: {correctWord}");
            Console.WriteLine($"You have this many guesses: {numberOfGuess.GuessCount()}\n");

            for (int i = 0; i < correctWord.Count(); i++) {
                Console.Write("- ");
            }
            Console.WriteLine("\n");
            while(guessDone < numberOfGuess.GuessCount())
            {
                playerGuesses.Add(playerGuessing.playerGuess());
                foreach(var letters in playerGuesses)
                {
                    if(correctWord.Contains(letters))
                    {
                        Console.WriteLine($"You guessed a correct letter: {letters}");
                    } else {
                        Console.WriteLine($"You guessed a wrong letter: {letters}");
                    }
                }
                guessDone++;
            }
            
        }
    }
 
}