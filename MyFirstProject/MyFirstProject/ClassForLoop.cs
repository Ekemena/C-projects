using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyFirstProject
{
    internal class ClassForLoop
    {
        public static void myForLoop()
        {
            //For loop
            Console.WriteLine("How many times do you want to say hi");
            int loopCount = Convert.ToInt32(Console.ReadLine());

            Console.WriteLine("What do you want to repeat: ");
            string message = Console.ReadLine();


            if (loopCount <= 0)
            {
                Console.WriteLine("Please enter a value above 0");
            }
            else
            {
                for (int i = 0; i < loopCount; i++)
                {
                    Console.WriteLine(message);
                }
            }
        }
    }
}
