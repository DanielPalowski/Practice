using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace Practice
{
    internal class NumberAnalyzer
    {
        public void NumberAnalyzerHUB()
        {
            float number = NumberAnalyzerMenu();
            Console.WriteLine(NumberAnalyzerFunctionValue(number));
            Console.WriteLine(NumberAnalyzerFunctionEvenOrOdd(number));
            Console.WriteLine(NumberAnalyzerFunctionDivaded(number));
        }
        public float NumberAnalyzerMenu()
        {
            bool loopvalid = true;
            while (loopvalid)
            {
                Console.WriteLine("Enter a number to analyze: ");
                bool isValidNumber = float.TryParse(Console.ReadLine(), out float number);
                if (isValidNumber)
                {
                    Console.WriteLine("Your number is valid ! We can continue");
                    Console.WriteLine("---------------------------------------");
                    return number;
                }
                else
                {
                    Console.WriteLine("Invalid input. Please enter a valid number.");
                    Console.ReadLine();
                    Console.Clear();
                }
            }
            return 0;
        }
        public string NumberAnalyzerFunctionValue(float number)
        {
            string NumberValue = number switch
            {
                > 0 => "Positive",
                < 0 => "Negative",
                0 => "Zero",
                _ => "Number is not valid"
            };
            return NumberValue;
        }
        public string NumberAnalyzerFunctionEvenOrOdd(float number)
        {
            string NumberValue = (number % 2) switch
            {
                0 => "Even",
                > 0 => "Odd",
                _ => "Number is not valid"
            };
            return NumberValue;
        }
        public string NumberAnalyzerFunctionDivaded(float number)
        {
            if(number % 3 == 0 && number % 5 == 0)
            {
                return "Divided by both 3 and 5";
            }
            else if (number % 3 == 0)
            {
                return "Divided by 3";
            }
            else if (number % 5 == 0)
            {
                return "Divided by 5";
            }
            else
            {
                return "Not divided by either 3 or 5";
            }
        }
    }
}
