using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace firstclass
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("enter your first number");
            int number1 = int.Parse(Console.ReadLine());
            Console.WriteLine("enter your second number");
            int number2 = int.Parse( Console.ReadLine());
            Console.WriteLine("enter your opeartor");
            string opt = Console.ReadLine();

            if (opt == "+")
            {
                Console.WriteLine("Result: " + (number1 + number2));
            }
            else if (opt == "-")
            {
                Console.WriteLine("Result: " + (number1 - number2));
            }

            else if (opt == "*")
            {
                Console.WriteLine("Result: " + (number1 * number2));
            }

            else if (opt == "/")
            {
                Console.WriteLine("Result: " + (number1 / number2));
            }
            else
            {
                Console.WriteLine("Invalid operator. Please use +, -, *, or /.");
            }
        }
    }
}
    

