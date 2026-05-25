namespace Flights_Console
{
    public class Program
    {
        static void Main(string[] args)
        {
            var flights = Flight.LoadFromJson("flights.json");
            var airlines = Airline.LoadFromJson("airlines.json");
            Console.WriteLine("4.feladat:");
            if(flights.Count == 0)
            {
                Console.WriteLine("\tA járatokat tartalmazó állomány beolvasása sikertelen!");
            }
            if (airlines.Count == 0)
            {
                Console.WriteLine("\tA légitársaságokat tartalmazó állomány beolvasása sikertelen!");
            }
            if(airlines.Count > 0 && flights.Count > 0)
            {
                Console.WriteLine("\tFájlok sikeresen beolvasva!");
            }
            double maxIdo = 0;
            do
            {
                Console.Write("\n6.feladat: Kérem adja meg a maximális időt órában: ");
                string input = Console.ReadLine()!.Replace('.',',');
                if(!double.TryParse(input, out maxIdo) || maxIdo <= 0)
                {
                    Console.WriteLine("\tHibás érték! Kérjük adjon meg 0 - nál nagyobb számot!");
                }
            }
            while (maxIdo <= 0);

            //7.feladat
            foreach(var f in flights)
            {
                if(f.flight_duration != null && f.flight_duration > 0 && f.flight_duration < maxIdo)
                {
                    Console.WriteLine($"\t{f.destination} - {f.flight_duration} ({f.date})");
                }
            }

            //8.feladat:
            Console.WriteLine("\n8.feladat: A maximális eltelt órák száma két légitársaság útjai között: ");
            foreach(var a in airlines)
            {
                var airline = flights.Where(f => f.airline_id == a.id).OrderBy(f => f.date).ToList();

                double maxDiff = 0;

                for(int i = 1; i < airline.Count; i++)
                {
                    TimeSpan diff = airline[i].date - airline[i - 1].date;

                    if(diff.TotalHours > maxDiff)
                    {
                        maxDiff = diff.TotalHours;
                    }
                }

                Console.WriteLine($"\t{a.name}: {(int)maxDiff} óra");
            }
        }
    }
}
