using System;
using System.Runtime.Intrinsics.X86;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Exercise_8_For_loops_first_practice
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Prompt for and get a maximum number from the user
            Console.Write("Enter a number between (1-100): ");

            //get number user entered store it in a variable & convert user input to an integer
            int userInput = int.Parse(Console.ReadLine());

            // Print all the even numbers starting from 0 but stop when we reach the number the user entered
            for (int i = 0; i <= userInput; i += 2)
            {
                Console.WriteLine(i);
            }



            Console.Write(" Enter a number to display the width of stars you want: ");
            int userAnswer = int.Parse(Console.ReadLine()); 

            for (int starTracker = 0; starTracker < userAnswer; starTracker += 1)
            {
                Console.Write("*");
            }

        }          
    }
}


