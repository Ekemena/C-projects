using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyFirstProject
{
    internal class ClassTest
    {
        public static void myTest()
        {
            int age = 23;

            string textBigNumber = "-90000000";
            long bigNumber = Convert.ToInt64(textBigNumber);

            bool isMale = true;
            Console.WriteLine(isMale);

            bool isFemale = false;
            Console.WriteLine(isFemale);

            string name = "Atonuje Ekemena";

            Console.WriteLine($"age is {age} and name {name} and bignumber {bigNumber}");
            Console.WriteLine(long.MaxValue);

            Console.WriteLine("Big Number long interger");
            Console.WriteLine(bigNumber);

            Console.WriteLine("Cash Amount");
            decimal money = 14.88M;
            Console.WriteLine(money);


            Console.WriteLine("Operations in C#");


            age++;
            Console.WriteLine(age);

            age--;
            Console.WriteLine(age);

            Console.WriteLine("Enter your firstname: ");
            String firstname = Console.ReadLine();
            Console.WriteLine("Enter your Age ");
            int myage = Convert.ToInt32(Console.ReadLine());

            Console.WriteLine("Your firstname  is " + firstname + "and your age " + myage);

            
            if (myage < 0 || myage > 150)
            {
                Console.WriteLine("Invalid age!");
            }
            else
            {
                Console.WriteLine("Valid age!");
                if (myage >= 20 && myage <= 25)
                {
                    Console.WriteLine("You are between 18 and 25 ");
                }
                else if (myage >= 26)
                {
                    Console.WriteLine("You are 26 or Older");
                }
            }

            double result = Math.Round(69.9990);
            int result2 = Math.Min(5, 67);
            Console.WriteLine(result2);
            String Alphabet = "abcdefghijklmnopqrstuvwxyz";
            String Alphabet2 = " ABCDEFGHIJKLMNOPQRSTUVWXYZ";

            String finalAlphabet = string.Concat(Alphabet + Alphabet2); //string concatination
            Console.WriteLine("the length of alphabet = " + Alphabet.Length);
            Console.WriteLine(Alphabet.ToUpper());

            Console.WriteLine(finalAlphabet.ToUpper());

            Console.WriteLine($"All alphabet letters are: {Alphabet2}"); //sting interpolation

            String mystring = "Hello World";
            Console.WriteLine(mystring);
            Console.WriteLine("index of " + mystring.IndexOf("W"));


            //Conditional true : false
            string myresult = age >= 10 ? "Valid" : "Invalid";
            Console.WriteLine(myresult);

            //Formating
            double value = 1000D / 12.34D;
            Console.WriteLine("Format value here");
            Console.WriteLine(value);
            Console.WriteLine(string.Format("{0:0}", value));
            Console.WriteLine(string.Format("{0:0.0}", value));
            Console.WriteLine(string.Format("{0:0.00}", value));

            double moneyR = -10D / 3D;
            Console.WriteLine("Money here");
            Console.WriteLine(moneyR);
            Console.WriteLine(string.Format("-$10 / $3 = ${0:0.00}", moneyR));
            Console.WriteLine(moneyR.ToString("C", CultureInfo.CurrentCulture)); //conver to currency
            Console.WriteLine(moneyR.ToString("C", CultureInfo.CreateSpecificCulture("en-GB"))); //conver to currency
            Console.WriteLine(moneyR.ToString("C", CultureInfo.CreateSpecificCulture("en-AU"))); //conver to currency

            bool success = true;

            while (success)
            {
                Console.WriteLine("Enter a number");
                string inputNum = Console.ReadLine();

                if (int.TryParse(inputNum, out int Numb))
                {
                    success = false;
                    Console.WriteLine(Numb);
                }
                else
                {
                    Console.WriteLine("Convert failed! you enter invalid number, Enter again!");
                }
            }
        }
    }
}
