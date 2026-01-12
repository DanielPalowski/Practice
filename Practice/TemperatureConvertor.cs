using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Practice
{
    internal class TemperatureConvertor
    {
        public float TemperatureConverter()
        {

            float temperature = 0;
            char userChoice = TemperatureConverterMenu();
            switch (userChoice)
            {
                case '1':
                    temperature = TemperatureConvertorCtoF();
                    break;

                case '2':
                    temperature = TemperatureConvertorFtoC();
                    break;
                default:
                    Console.WriteLine("Error");
                    break;
            }
            return temperature;
        }


        public char TemperatureConverterMenu()
        {
            Console.WriteLine("**************************************");
            Console.WriteLine("Welcome to the Temperature Converter!");
            Console.WriteLine("**************************************");
            Console.WriteLine("1. C to F ");
            Console.WriteLine("2. F to C ");

            char userChoice = Console.ReadLine()[0];
            Console.Clear();
            return userChoice;
        }
        public float TemperatureConvertorCtoF()
        {
            float temperature;
            bool correctAnswerLoop = true;
            while (correctAnswerLoop)
            {
                Console.WriteLine("Write a C you want to convert");
                string celsius = Console.ReadLine();
                bool isNumber = float.TryParse(celsius, out float floatCelsius);
                if (isNumber)
                {
                    return temperature = floatCelsius * (9f / 5) + 32;
                }
                else
                {
                    Console.WriteLine("That is not a number!");
                    Console.ReadLine();
                    Console.Clear();
                }
            }
            return 0;
        }
        public float TemperatureConvertorFtoC()
        {
            float temperature;
            bool correctAnswerLoop2 = true;
            while (correctAnswerLoop2)
            {
                Console.WriteLine("Write a F you want to convert");
                string Fahrenheit = Console.ReadLine();
                bool isNumber = float.TryParse(Fahrenheit, out float floatFahrenheit);
                if (isNumber)
                {
                    return temperature = (floatFahrenheit - 32) * (5f / 9);
                }
                else
                {
                    Console.WriteLine("That is not a number!");
                    Console.ReadLine();
                    Console.Clear();
                }
            }
            return 0;
        }
    }
}
