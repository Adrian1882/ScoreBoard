/*
 * Author: Adrian Vazquez Berrios
 * Date: December 11, 2026
 * Course: COMP2120
 * Description: Console-based Top 10 Score Board using parallel arrays.
 *              Displays the top 10 scores, validates new entries, and updates
 *              the rankings while discarding scores that do not make the top 10.
 */

using System;

namespace ScoreBoardApp
{
   class Program
   {
      static void Main(string[] args)
      {
         // Parallel arrays pre-filled with initial Top 10 rankings
         string[] playerNames = {
                "hbruckman", "mvargas", "makbro", "Onizuka", "kintaro oe",
                "madisson", "kirito", "Vmars", "camija", "irisacc"
            };

         int[] playerScores = {
                9999, 8888, 7777, 6666, 5555,
                1234, 444, 333, 222, 111
            };

         bool isRunning = true;

         while (isRunning)
         {
            // 1. Display Top 10 Scores
            Console.Clear();
            Console.WriteLine("Welcome to Bruckman's Score Board!\n");

            for (int i = 0; i < playerNames.Length; i++)
            {
               // Left-align username (16 chars) and right-align score (4 chars)
               Console.WriteLine("{0, -16} | {1, 4}", playerNames[i], playerScores[i]);
            }

            Console.WriteLine();

            // 2. Ask user to add a new score or exit
            string choice = ReadMenuOption();

            if (choice == "X")
            {
               // 3. Exit program
               isRunning = false;
               Console.WriteLine("Thank you for using Bruckman's Score Board! Have a nice day!");
            }
            else if (choice == "N")
            {
               // 4. Ask for valid username (1 to 16 characters)
               string enteredName = ReadValidUsername();

               // 5. Ask for valid score (0 to 9999)
               int enteredScore = ReadValidScore();

               // 6 & 7. Insert into Top 10 if qualified and shift lower scores down
               UpdateScoreBoard(playerNames, playerScores, enteredName, enteredScore);
            }
         }
      }

      /// <summary>
      /// Ensures the user selects either 'N' or 'X'.
      /// </summary>
      static string ReadMenuOption()
      {
         while (true)
         {
            Console.Write("Enter [N] New Score or [X] Exit: ");
            string input = Console.ReadLine()?.Trim().ToUpper() ?? "";

            if (input == "N" || input == "X")
            {
               return input;
            }

            Console.WriteLine("Error: Invalid choice. Enter N or X.");
         }
      }

      /// <summary>
      /// Ensures the username is between 1 and 16 characters and not blank spaces.
      /// </summary>
      static string ReadValidUsername()
      {
         while (true)
         {
            Console.Write("Username: ");
            string input = Console.ReadLine() ?? "";

            if (!string.IsNullOrWhiteSpace(input) && input.Length >= 1 && input.Length <= 16)
            {
               return input;
            }

            Console.WriteLine("Error: Username must have 1 to 16 characters.");
         }
      }

      /// <summary>
      /// Ensures the score is a whole number between 0 and 9999 using int.TryParse().
      /// </summary>
      static int ReadValidScore()
      {
         while (true)
         {
            Console.Write("Score: ");
            string input = Console.ReadLine() ?? "";

            if (int.TryParse(input, out int validScore) && validScore >= 0 && validScore <= 9999)
            {
               return validScore;
            }

            Console.WriteLine("Error: Score must be a number from 0 to 9999.");
         }
      }

      /// <summary>
      /// Evaluates from bottom to top. Shifts lower scores down if the new score
      /// beats them, and places the new entry in its sorted spot.
      /// </summary>
      static void UpdateScoreBoard(string[] names, int[] scores, string newName, int newScore)
      {
         int lastPos = scores.Length - 1;

         // Dismiss entry if it does not beat the 10th place score
         if (newScore <= scores[lastPos])
         {
            Console.WriteLine("\nScore did not make the Top 10. Press Enter to continue...");
            Console.ReadLine();
            return;
         }

         // Start from bottom (index 9) and shift down while newScore is greater
         int insertPos = lastPos;

         while (insertPos > 0 && newScore > scores[insertPos - 1])
         {
            scores[insertPos] = scores[insertPos - 1];
            names[insertPos] = names[insertPos - 1];
            insertPos--;
         }

         // Insert new entry into its corresponding spot
         scores[insertPos] = newScore;
         names[insertPos] = newName;
      }
   }
}