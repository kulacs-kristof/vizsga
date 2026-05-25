namespace Flights_Console
{
    public class Program
    {
        static void Main(string[] args)
        {
            var airlines = Airline.LoadFromJson("airlines.json");
            var flights = Flight.LoadFromJson("flights.json");
            Console.WriteLine("4.feladat:");
            if(airlines.Count == 0)
            {
                Console.WriteLine("\tA légitársaságokat tartalmazó állomány beolvasása sikertelen!");
            }
            if (flights.Count == 0)
            {
                Console.WriteLine("\tA járatokat tartalmazó állomány beolvasása sikertelen!");
            }
            if(flights.Count != 0 && airlines.Count != 0)
            {
                Console.WriteLine("\tFájlok beolvasása sikeres");
            }

            //6.feladat
            double maxido = 0;

            do
            {
                Console.Write("6.feladat: Adjon meg egy pozitív valós számot: ");

                string input = Console.ReadLine()!.Replace('.', ',');

                if (!double.TryParse(input, out maxido) || maxido <= 0)
                {
                    Console.WriteLine("\tHibás érték! Kérjük adjon meg 0-nál nagyobb számot!");
                }

            } while (maxido <= 0);

            //7.feladat
            foreach (var f in flights)
            {
                if(f.flight_duration != null && f.flight_duration <= maxido && f.flight_duration > 0)
                {
                    Console.WriteLine($"\t{f.destination} - {f.flight_duration} ({f.date})");
                }
            }

            //8.feladat - megold.1
            Console.WriteLine($"\n8.feladat: A maximális eltelt órák száma két légitársaság útjai között: ");
            foreach (var airline in airlines)
            {
                var vizsgalt = new List<Flight>();
                var kulonbsegMax = 0;
                foreach (var flight in flights)
                {
                    if (flight.airline_id == airline.id)
                    {
                        vizsgalt.Add(flight);
                    }
                }
                for (int i = 1; i < vizsgalt.Count; i++)
                {
                    var elso = vizsgalt[i - 1];
                    var masodik = vizsgalt[i];
                    if ((int)(masodik.date - elso.date).TotalHours > kulonbsegMax)
                    {
                        kulonbsegMax = (int)(masodik.date - elso.date).TotalHours;
                    }
                }
                Console.WriteLine($"\t{airline.name}: {kulonbsegMax} óra");
            }

            //8.feladat - megold.2
            Console.WriteLine($"\n8.feladat: A maximális eltelt órák száma két légitársaság útjai között: ");

            foreach (var airline in airlines)
            {
                var airlineFlights = flights.Where(f => f.airline_id == airline.id).OrderBy(f => f.date).ToList();

                double maxKulonbseg = 0;

                for (int i = 1; i < airlineFlights.Count; i++)
                {
                    TimeSpan diff = airlineFlights[i].date - airlineFlights[i - 1].date;

                    if (diff.TotalHours > maxKulonbseg)
                    {
                        maxKulonbseg = diff.TotalHours;
                    }
                }

                Console.WriteLine($"\t{airline.name}: {maxKulonbseg:F2} óra");
            }
        }
    }
}
