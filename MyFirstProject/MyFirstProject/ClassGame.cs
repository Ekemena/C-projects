using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyFirstProject
{
    internal class ClassGame
    {
         public static void myGame()
        {
            //Game
            Console.WriteLine("Enter the first number");
            String numberAinput = Console.ReadLine();
            int numberA = Convert.ToInt32(numberAinput);

            Console.WriteLine("Enter the second number");
            String numberBinput = Console.ReadLine();
            int numberB = Convert.ToInt32(numberBinput);

            int answer = numberA * numberB;

            Console.WriteLine("Value of " + numberA + " X " + numberB + ": ");
            string answerInput = Console.ReadLine();

            int actualAnswer = Convert.ToInt32(answerInput);



            while (answer != actualAnswer)
            {

                Console.WriteLine("Enter your answer: ");
                answerInput = Console.ReadLine();
                actualAnswer = Convert.ToInt32(answerInput);

                if (answer != actualAnswer)
                {
                    Console.WriteLine("Close but it was wrong!!");
                }

            }

            Console.WriteLine("Well Done! your correct!");
        }
    }
        
}
