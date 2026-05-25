using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace Flights_Console
{

    public class Airline
    {
        public int id { get; set; }
        public string? name { get; set; }

        public static List<Airline>? LoadFromJSON(string fileName)
        {
            try
            {
                string jsonAsStr = File.ReadAllText(fileName);
                return JsonSerializer.Deserialize<List<Airline>>(jsonAsStr);
            }
            catch (Exception)
            {
                return null;
            }
           
        }
    }

}
