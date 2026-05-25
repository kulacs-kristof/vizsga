using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GuestControlSys_Console
{
    public class Guest
    {
        public string Name { get; set; }
        public string CardNum { get; set; }
        public string EnterDate { get; set; }
        
        public static List<Guest> LoadFromCSV(string fileName = "entries.csv")
        {
            var list = new List<Guest>();
            var sorok = File.ReadAllLines(fileName);
            foreach (var item in sorok)
            {
                var adat = item.Split(';');
                Guest guest = new Guest();
                guest.Name = adat[0];
                guest.CardNum = adat[1];
                guest.EnterDate = adat[2];
                list.Add(guest);
            }
            return list;
        }
    }
}
