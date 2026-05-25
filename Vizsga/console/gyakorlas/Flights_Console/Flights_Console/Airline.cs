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
        public string name { get; set; }

        public Airline(int id, string name)
        {
            this.id = id;
            this.name = name;
        }

        public static List<Airline> LoadFromJson(string fileName)
        {
            try
            {
                return JsonSerializer.Deserialize<List<Airline>>(File.ReadAllText(fileName)) ?? new List<Airline>();
            }
            catch
            {
                return new List<Airline>();
            }
        }

        public Airline()
        {
            
        }
    }
}
