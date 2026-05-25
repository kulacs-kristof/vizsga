using System.Linq;

namespace Tanosvenyek_Console
{
    public class Program
    {
        static void Main(string[] args)
        {
            var telepulesek = Telepules.LoadFromJson();
            var utvonalak = Utvonal.LoadFromJson();
            var db = 0;
            List<string> tanosveny = new List<string>();
            Console.WriteLine($"6.feladat: Összesen {db} tanösvény van, melynek neve tartalmazza a hegy vagy völgy szót, ezek az alábbiak:");
            foreach (var ut in utvonalak)
            {
                string nev = ut.nev.ToLower();
                if ( (nev.Contains("hegy") && !tanosveny.Contains(ut.nev) || (nev.Contains("völgy") && !tanosveny.Contains(ut.nev))))
                {
                    db++;
                    tanosveny.Add(ut.nev);
                    Console.WriteLine($"\t{ut.nev}");
                }
            }

            Console.WriteLine("\n7.feladat: Útvonal településenként");
            foreach (var t in telepulesek)
            {
                var utak = utvonalak.Where(u => u.telepulesid == t.id).ToList();
                if( utak.Count >= 3)
                {
                    int darab = utak.Count();
                    double maxHossz = utak.Max(u => u.hossz);
                    Console.WriteLine($"\t{t.nev}: {darab} db útvonal található - leghosszabb: {maxHossz} km");
                }
            }
        }
    }
}
