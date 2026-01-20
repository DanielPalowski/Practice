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
            public string region { get; set; }
            public string country { get; set; }
            public string tz_id { get; set; }
            public string localtime { get; set; }
        }

        protected class Current
        {
            public double temp_c { get; set; }
            public double temp_f { get; set; }
            public double feelslike_c { get; set; }
            public double feelslike_f { get; set; }
            public double windchill_c { get; set; }
            public double windchill_f { get; set; }
            public int humidity { get; set; }
            public double wind_kph { get; set; }
            public double wind_mph { get; set; }
            public double cloud { get; set; }
            public double uv { get; set; }
            public Condition condition { get; set; }
        }
        protected class Condition
        {
            public string text { get; set; }
            public string icon { get; set; }
            public int code { get; set; }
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
