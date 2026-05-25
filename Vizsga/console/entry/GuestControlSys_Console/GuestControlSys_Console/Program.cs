namespace GuestControlSys_Console
{
    public class Program
    {
        static void Main(string[] args)
        {
            var guests = Guest.LoadFromCSV();
            bool talalt = false;
            do
            {
                Console.Write("5.feladat: Adjon meg egy beléptető kártya számot: ");
                string kartyaszam = Console.ReadLine();
                foreach(var g in guests)
                {
                    if(kartyaszam.ToUpper() == g.CardNum.ToUpper())
                    {
                        talalt = true;
                        Console.WriteLine($"\tNév: {g.Name}\n\tBeléptető kártya száma: {g.CardNum}\n\tBelépett: {g.EnterDate}");
                        break;
                    }
                }
                if (!talalt)
                {
                    Console.WriteLine("\tNincs ilyen kártyaszám!");
                }
            }
            while( !talalt );

            try
            {
                var betuk = guests.GroupBy(g => g.Name[0].ToString().ToUpper()).OrderBy(g=>g.Key).ToList();
                using(StreamWriter sw = new StreamWriter("entries_groups.txt"))
                {
                    foreach(var b in betuk)
                    {
                        sw.WriteLine($"{b.Key} betűvel kezdődő nevek ({b.Count()}):");

                        foreach(var g in b)
                        {
                            sw.WriteLine($"\t{g.Name}");
                        }
                    }
                }
                Console.WriteLine("6.feladat: Fájl írása sikeres!");
            }
            catch
            {
                Console.WriteLine("Hiba! Fájl írása sikertelen!");
            }
        }
    }
}
