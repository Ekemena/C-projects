using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyFirstProject
{
    internal class ClassMultiplicationTable
    {
        public static void multiplicationTable()
        {
            //Creating Times Table 
            Console.WriteLine("Enter a number");
            int number = Convert.ToInt32(Console.ReadLine());

            for (int i = 1; i <= 10; i++)
            {
                Console.WriteLine("{0} X {1} = {2}", number, i, i * number); //format 0,1,2 is how the number calculated will be palaced.
            }
        }
    }
    }

