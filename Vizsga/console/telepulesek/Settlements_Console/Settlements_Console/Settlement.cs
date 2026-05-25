using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace Settlements_Console
{
    public class Settlement
    {
        public int id { get; set; }
        public string name { get; set; }
        public string countyname { get; set; }
        public string region { get; set; }
        public int population { get; set; }
        public double areasize { get; set; }
        public Settlement(int id, string name, string countyname, string region, int population, double areasize)
        {
            this.id = id;
            this.name = name;
            this.countyname = countyname;
            this.region = region;
            this.population = population;
            this.areasize = areasize;
        }

        public static List<Settlement> LoadFromJson(string fileName = "settlements.json")
        {
            try
            {
                return JsonSerializer.Deserialize<List<Settlement>>(File.ReadAllText(fileName)) ?? new List<Settlement>();
            }
            catch
            {
                return new List<Settlement>();
            }
        }
    }
}
