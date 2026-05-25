using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace Pilots_Console
{
    public class Pilot
    {
        public int id { get; set; }
        public string name { get; set; }
        public string gender { get; set; }
        public DateOnly? birthdate { get; set; }
        public string nation { get; set; }
        public Pilot(int id, string name, string gender, DateOnly? birthdate, string nation)
        {
            this.id = id;
            this.name = name;
            this.gender = gender;
            this.birthdate = birthdate;
            this.nation = nation;
        }

        public static List<Pilot> LoadFromJson(string fileName = "pilots.json")
        {
            try
            {
                var jsonText = File.ReadAllText(fileName);
                return JsonSerializer.Deserialize<List<Pilot>>(jsonText) ?? new List<Pilot>();
            }
            catch
            {
                return new List<Pilot>();
            }
        }
    }
}
