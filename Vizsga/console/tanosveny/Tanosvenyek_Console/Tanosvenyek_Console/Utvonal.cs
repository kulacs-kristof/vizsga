using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace Tanosvenyek_Console
{
    public class Utvonal
    {
        public int azon { get; private set; }
        public string nev { get; private set; }
        public double hossz { get; private set; }
        public int allomas { get; private set; }
        public double ido { get; private set; }
        public bool vezetes { get; private set; }
        public int telepulesid { get; private set; }
        public Utvonal(int azon, string nev, double hossz, int allomas, double ido, bool vezetes, int telepulesid)
        {
            this.azon = azon;
            this.nev = nev;
            this.hossz = hossz;
            this.allomas = allomas;
            this.ido = ido;
            this.vezetes = vezetes;
            this.telepulesid = telepulesid;
        }
        public static List<Utvonal> LoadFromJson(string fileName = "utak.json")
        {
            try
            {
                var jsonText = File.ReadAllText(fileName);
                return JsonSerializer.Deserialize<List<Utvonal>>(jsonText) ?? new List<Utvonal>();
            }
            catch
            {
                return new List<Utvonal> { };
            }
        }
    }
}
