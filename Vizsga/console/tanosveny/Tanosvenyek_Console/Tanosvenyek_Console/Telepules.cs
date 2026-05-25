using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace Tanosvenyek_Console
{
    public class Telepules
    {
        public int id { get; private set; }
        public string nev { get; private set; }

        public Telepules(int id, string nev)
        {
            this.id = id;
            this.nev = nev;
        }

        public static List<Telepules> LoadFromJson(string fileName = "telepulesek.json")
        {
            try
            {
                var jsonText = File.ReadAllText(fileName);
                return JsonSerializer.Deserialize<List<Telepules>>(jsonText) ?? new List<Telepules>();
            }
            catch
            {
                return new List<Telepules> { };
            }
        }
    }
}
