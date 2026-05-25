using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Kiosk
{
    public class CartItemModel : ProductModel
    {
        public int Count { get; set; }

        public string CountAndPrice
        {
            get
            {
                return $"{Count} db, összesen: {Count * Price} Ft";
            }
        }
    }
}
