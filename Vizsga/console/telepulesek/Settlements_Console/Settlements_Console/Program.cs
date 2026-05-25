namespace Settlements_Console
{
    public class Program
    {
        static void Main(string[] args)
        {
            var telepulesek = Settlement.LoadFromJson();

            //5.feladat
            Console.WriteLine("5.feladat:");
            var megyek = telepulesek.GroupBy(t => t.countyname).Select(m=> new
            {
                Megye = m.Key,
                Lakossag = m.Sum(t=>t.population),
                Terulet = m.Sum(t=>t.areasize)
            }).OrderBy(g=> g.Lakossag).First();

            Console.WriteLine($"Legkevesebben {megyek.Megye} megyében laknak ({megyek.Lakossag} fő), melynek területe {megyek.Terulet:F2} km2");

            //6.feladat
            Console.WriteLine("6.feladat:");
            try
            {
                var megye = telepulesek.GroupBy(t => t.countyname).OrderBy(t=>t.Key);
                using(StreamWriter sw = new StreamWriter("settlements_groups.txt"))
                {
                    foreach(var m in megye)
                    {
                        sw.WriteLine($"{m.Key} megye - régiók száma: {m.Select(t => t.region).Distinct().Count()}");
                        foreach(var g in m)
                        {
                            sw.WriteLine($"\t{g.name}");
                        }
                    }
                }
                Console.WriteLine("Fájl írás sikeres");
            }
            catch
            {
                Console.WriteLine("Hiba a fájl írása során!");
            }
        }
    }
}
