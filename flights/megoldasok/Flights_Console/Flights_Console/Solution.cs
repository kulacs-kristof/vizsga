using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Flights_Console
{
    public static class Solution
    {
        public static List<Flight>? Flights { get; set; }
        public static List<Airline>? Airlines { get; set; }

        public static Dictionary<string, int> GetStat()
        {
            Dictionary<string, int> stat = new Dictionary<string, int>();
            foreach (var a in Airlines!)
            {
                List<Flight>? flightsByAirline = Flights?.Where(x => x.airline_id == a.id).ToList();
                int max = 0;
                for (int i = 0; i < flightsByAirline?.Count-1; i++)
                {
                    int hours = (int)(flightsByAirline![i + 1].date - flightsByAirline[i].date).TotalHours;
                    if(max < hours)
                        max = hours;
                }
                stat.Add(a.name!, max);
            }
            return stat;
        }


        public static List<Flight>? GetByInput(float inputNum) => Flights?.Where(x => x.flight_duration < inputNum).ToList();


        public static string FilesRead()
        {
            bool isOk = true;
            string errorMsg = "";
            Flights = Flight.LoadFromJSON("Files/flights.json");
            Airlines = Airline.LoadFromJSON("Files/airlines.json");
            if(Flights == null)
            {
                errorMsg += "\tA járatok tartalmazó állomány beolvasása sikertelen!\n";
                isOk = false;
            }
            if(Airlines == null)
            {
                errorMsg += "\tA légitársaságokat tartalmazó állomány beolvasása sikertelen!";
                isOk = false;
            }
            if (isOk)
                return "\tFájlok sikeresen beolvasva!";
            return errorMsg;
        }


    }
}
