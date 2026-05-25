namespace Pilots_Console
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var pilotak = Pilot.LoadFromJson();
            Console.Write("5.feladat: Adja meg a név egy részletét:");
            var nev = Console.ReadLine().ToLower();
            var talalat = 0;
            foreach (var p in pilotak)
            {
                var nevek = p.name.ToLower().Split(' ');
                var vezeteknev = nevek[0];
                var keresztnev = nevek.Length > 1 ? nevek[1] : "";
                if (vezeteknev.StartsWith(nev) || keresztnev.StartsWith(nev))
                {
                    talalat++;
                    Console.WriteLine($"\t{p.id}\t{p.name}\t{p.birthdate}\t{p.gender}\t{p.nation}");
                }
            }
            if (talalat == 0)
            {
                Console.WriteLine($"Nem található pilóta a {nev} névrészlettel!");
            }

            try
            {
                var groups = pilotak.GroupBy(p => p.nation).OrderBy(p => p.Key);

                using(StreamWriter sw = new StreamWriter("pilot_groups.txt"))
                {
                    foreach(var g in groups)
                    {
                        sw.WriteLine($"{g.Key.ToUpper()} ({g.Count()}) fő:");

                        foreach (var p in g)
                        {
                            sw.WriteLine($"\t{p.name} - {p.birthdate?.ToString("yyyy. MM. dd.")}");
                        }
                    }
                }
                Console.WriteLine("6.feladat: pilot_groups.txt sikeresen megírva!");
            }
            catch
            {
                Console.WriteLine("Hiba! Fájl írása sikertelen!");
            }
        }
    }
}
