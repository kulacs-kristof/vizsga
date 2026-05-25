using System;
using System.Collections.Generic;
using System.Linq;

namespace RealEstate
{
    class Program
    {
        static void Main(string[] args)
        {
            // Task 5: Load data from CSV
            string csvFile = "realestates.csv";
            List<Ad> ads = Ad.LoadFromCsv(csvFile);

            // Task 6: Average area of ground floor properties (floors == 0 means ground floor)
            var groundFloor = ads.Where(a => a.Floors == 0).ToList();
            double avgArea = groundFloor.Average(a => a.Area);
            Console.WriteLine($"1. Földszinti ingatlanok átlagos alapterülete: {avgArea:F2} m2");

            // Task 8: Find the nearest free-of-charge property to Mesevár óvoda
            double lat = 47.4164220114023;
            double lon = 19.066342425796986;

            var freeAds = ads.Where(a => a.FreeOfCharge).ToList();
            var nearest = freeAds.OrderBy(a => a.DistanceTo(lat, lon)).First();

            Console.WriteLine("2. Mesevár óvodához légvonalban legközelebbi tehermentes ingatlan adatai:");
            Console.WriteLine($"       Eladó neve    : {nearest.Seller.Name}");
            Console.WriteLine($"       Eladó telefonja: {nearest.Seller.Phone}");
            Console.WriteLine($"       Alapterület   : {nearest.Area}");
            Console.WriteLine($"       Szobák száma  : {nearest.Rooms}");

            Console.ReadKey();
        }
    }
}
