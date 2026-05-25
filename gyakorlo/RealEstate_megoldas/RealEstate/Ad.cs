using System;
using System.Collections.Generic;
using System.IO;
using System.Text;

namespace RealEstate
{
    public class Ad
    {
        public int Area { get; set; }
        public Category Category { get; set; }
        public DateTime CreateAt { get; set; }
        public string Description { get; set; }
        public int Floors { get; set; }
        public bool FreeOfCharge { get; set; }
        public int Id { get; set; }
        public string ImageUrl { get; set; }
        public string LatLong { get; set; }
        public int Rooms { get; set; }
        public Seller Seller { get; set; }

        public Ad(int id, int rooms, string latlong, int floors, int area,
                  string description, bool freeOfCharge, string imageUrl,
                  DateTime createAt, Seller seller, Category category)
        {
            Id = id;
            Rooms = rooms;
            LatLong = latlong;
            Floors = floors;
            Area = area;
            Description = description;
            FreeOfCharge = freeOfCharge;
            ImageUrl = imageUrl;
            CreateAt = createAt;
            Seller = seller;
            Category = category;
        }

        // Task 3: Static method to load data from CSV
        public static List<Ad> LoadFromCsv(string fileName)
        {
            var ads = new List<Ad>();
            var lines = File.ReadAllLines(fileName, Encoding.UTF8);

            for (int i = 1; i < lines.Length; i++)
            {
                var fields = lines[i].Split(';');
                if (fields.Length < 14) continue;

                int id = int.Parse(fields[0]);
                int rooms = int.Parse(fields[1]);
                string latlong = fields[2];
                int floors = int.Parse(fields[3]);
                int area = int.Parse(fields[4]);
                string description = fields[5];
                bool freeOfCharge = fields[6] == "1";
                string imageUrl = fields[7];
                DateTime createAt = DateTime.Parse(fields[8]);
                int sellerId = int.Parse(fields[9]);
                string sellerName = fields[10];
                string sellerPhone = fields[11];
                int categoryId = int.Parse(fields[12]);
                string categoryName = fields[13];

                var seller = new Seller(sellerId, sellerName, sellerPhone);
                var category = new Category(categoryId, categoryName);

                ads.Add(new Ad(id, rooms, latlong, floors, area, description,
                               freeOfCharge, imageUrl, createAt, seller, category));
            }

            return ads;
        }

        // Task 7: DistanceTo using Pythagorean theorem
        public double DistanceTo(double lat, double lon)
        {
            var parts = LatLong.Split(',');
            double myLat = double.Parse(parts[0], System.Globalization.CultureInfo.InvariantCulture);
            double myLon = double.Parse(parts[1], System.Globalization.CultureInfo.InvariantCulture);

            double a = myLat - lat;
            double b = myLon - lon;
            return Math.Sqrt(a * a + b * b);
        }
    }
}
