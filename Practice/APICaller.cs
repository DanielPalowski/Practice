using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace Practice
{
    internal class APICaller : APIConstants
    {
        protected bool loop = true;
        public async Task MainCallerAsync()
        {
            //HttpClient Odesílá requesty, příjmá,...
            using HttpClient client = new HttpClient();

            //Přidává do requestu jméno, některé API nepříjmájí
            client.DefaultRequestHeaders.Add("User-Agent", "CSharpApp");

            string userCity = UserMenu();

            string url = APIConstants.GetApiURL(userCity);

            //JSON data z GET requesti API jsou uložený v response
            string response = await client.GetStringAsync(url);
            Console.WriteLine(response);

            // Deserialize - převědení JSON na C# objekt, abychom mohli používat JSON informace jako objekt
            WeatherResponse weather = JsonSerializer.Deserialize<WeatherResponse>(response);
            Console.WriteLine($"{weather.location.name}");

            Console.ReadLine();
        }
        public string UserMenu()
        {
            Console.WriteLine("*********************************************************************");
            Console.WriteLine("|                                                                   |");
            Console.WriteLine("|                       Welcome to Weather god !                    |");
            Console.WriteLine("|                                                                   |");
            Console.WriteLine("*********************************************************************");
            Console.WriteLine();
            Console.WriteLine("You need to follow these rules for the program to work properly !");
            Console.WriteLine("*********************************************************************");
            Console.WriteLine("1. Enter a city using plain characters only");
            Console.WriteLine("2. Without diacritics");
            Console.WriteLine("3. If there is a space in the city name, please enter '_' as a space");
            Console.WriteLine();
            Console.WriteLine("For example Česky Těšín = Cesky_Tesin");
            Console.WriteLine();
            Console.WriteLine("*********************************************************************");
            Console.WriteLine("Please enter a city you want to see weather off : ");
            Console.WriteLine("*********************************************************************");
            string userInput = Console.ReadLine();
            return userInput;
        }
        
    }

}
