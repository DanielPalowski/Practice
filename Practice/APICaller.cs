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

            while (loop)
            {
                string userCity = UserMenu();
                if (userCity.ToLower() == "1")
                {
                    loop = false;
                    break;

                }
                string url = APIConstants.GetApiURL(userCity);
                try
                {
                    //Celá JSON odpověď api
                    HttpResponseMessage responseStatus = await client.GetAsync(url);
                    int statusCode = (int)responseStatus.StatusCode;

                    if (statusCode == 200)
                    {
                        //JSON data z GET requesti API jsou uložený v response
                        string response = await client.GetStringAsync(url);
                        // Deserialize - převědení JSON na C# objekt, abychom mohli používat JSON informace jako objekt
                        WeatherResponse weather = JsonSerializer.Deserialize<WeatherResponse>(response);
                        PrintingData(weather);

                        Console.WriteLine("");
                        Console.WriteLine("Do you want to check another city ? Yes/No");
                        string userAnswer = Console.ReadLine();
                        if (userAnswer.ToLower() != "yes")
                        {
                            loop = false;
                        }
                        Console.Clear();
                    }
                    else
                    {
                        Console.WriteLine($"HTTP status code : {statusCode}");
                        switch(statusCode)
                        {
                            case 400:
                                Console.WriteLine("Bad Request - City name may be invalid !");
                                break;
                            case 401:
                                Console.WriteLine("Unauthorized ! Check your API");
                                break;
                            case 404:
                                Console.WriteLine("City not found - Check your spelling !");
                                break;
                            default:
                                Console.WriteLine("Internet Error");
                                break;
                        }
                        Console.ReadLine();
                        Console.Clear();
                    }
                }
                catch(Exception ex) 
                {
                    Console.WriteLine($"{ex.Message}");
                    Console.ReadLine();
                    Console.Clear();
                }
            }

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
            Console.WriteLine("Type '1' to end this application");
            Console.WriteLine("Please enter a city you want to see weather off : ");
            Console.WriteLine("*********************************************************************");
            string userInput = Console.ReadLine();
            return userInput;
        }
        //musí být protected ! Kdyby byla public, tak je více accessible než třída kterou má v sobě PrintingData metoda ! Musí být stejná úroveň 
        protected void PrintingData(WeatherResponse weather)
        {
            Console.Clear();
            Console.WriteLine("*********************************************************************************************************");
            Console.WriteLine($"You have selected city : {weather.location.name}, {weather.location.region}, {weather.location.country}");
            Console.WriteLine("*********************************************************************************************************");
            Console.WriteLine($"TimeZone {weather.location.tz_id}");
            Console.WriteLine("*********************************************************************************************************");
            Console.WriteLine($"Time when weather was measured : {weather.location.localtime} ");
            Console.WriteLine("*********************************************************************************************************");
            Console.WriteLine($"Tempeture is {weather.current.temp_c} C° which is {weather.current.temp_f} F");
            Console.WriteLine($"It feelslike {weather.current.feelslike_c} C° which is {weather.current.feelslike_c} F");
            Console.WriteLine($"Wind temperature is {weather.current.windchill_c} C° which is {weather.current.windchill_f} F");
            Console.WriteLine($"Humidity is {weather.current.humidity} %");
            Console.WriteLine("**********************************************************************************************************");
            Console.WriteLine($"Wind speed is {weather.current.wind_kph} KMH which is {weather.current.wind_mph} MPH");
            Console.WriteLine($"Sky is {weather.current.condition.text}, clouds are {weather.current.cloud} % of the sky and UV is {weather.current.uv} strong");
        }


    }

}
