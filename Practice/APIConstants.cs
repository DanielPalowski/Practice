using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Extensions.Configuration;

namespace Practice
{
    internal class APIConstants
    {
        protected class WeatherResponse
        {
            public Location location { get; set; }
            public Current current { get; set; }
        }

        protected class Location
        {
            public string name { get; set; }
        }

        protected class Current
        {
            public double temp_c { get; set; }
            public int humidity { get; set; }
        }
        protected static string GetApiURL(string city)
        {
            var config = new ConfigurationBuilder()
                .AddJsonFile("appsettings.json")
                .Build();

            string apiKey = config["ApiKey"];
            return $"https://api.weatherapi.com/v1/current.json?key={apiKey}&q={city}";
        }
    }
}
