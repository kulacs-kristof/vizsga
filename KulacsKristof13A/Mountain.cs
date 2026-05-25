using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KulacsKristof13A
{
    public partial class Mountain
    {
        public int Id { get; set; }
        public string Place { get; set; } = null!;  
        public string Start { get; set; } = null!;
        public string End { get; set; } = null!;
        public int Lenght { get; set; }
        public int Ascent { get; set; }
        public int Difficulty { get; set; }

    }
}
