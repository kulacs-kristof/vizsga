using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Flights_Console
{
    public class Flight
    {
        public int id { get; set; }
        public string destination { get; set; }
        public string gate { get; set; }
        public DateTime date { get; set; }
        public int airline_id { get; set; }
        public double? flight_duration { get; set; }
        public int price { get; set; }

        public Flight(int id, string destination, string gate, DateTime date, int airline_id, double? flight_duration, int price)
        {
            this.id = id;
            this.destination = destination;
            this.gate = gate;
            this.date = date;
            this.airline_id = airline_id;
            this.flight_duration = flight_duration;
            this.price = price;
        }

        public static List<Flight> LoadFromJson(string fileName)
        {
            try
            {
                return JsonSerializer.Deserialize<List<Flight>>(File.ReadAllText(fileName)) ?? new List<Flight>();
            }
            catch
            {
                return new List<Flight>();
            }
        }

        public Flight()
        {
            
        }
    }
}
