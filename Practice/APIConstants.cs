using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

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
        protected class ApiKey
        {
            public static string apiKeyVar = "e30a2298f23e4b1cbef211839261501";
        }
        protected static string GetApiURL(string city)
        {
            return $"https://api.weatherapi.com/v1/current.json?key={ApiKey.apiKeyVar}&q={city}";
        }
    }
}
