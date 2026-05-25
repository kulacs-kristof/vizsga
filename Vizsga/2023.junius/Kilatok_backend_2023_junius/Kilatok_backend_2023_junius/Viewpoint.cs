using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace Kilatok_backend_2023_junius
{
    public class Viewpoint
    {
        public int id { get; set; }
        [Required]
        [StringLength(50)]
        public string viewpointName { get; set; }
        [Required]
        [StringLength(30)]
        public string mountain { get; set; }
        [Required]
        public double height { get; set; }
        [Required]
        public string description { get; set; }
        public DateTime built { get; set; }
        [StringLength(50)]
        public string imageUrl { get; set; } = "http://elit.jedlik.eu/viewpoints/no-img.jpg";
        [Required]
        public int location { get; set; }
    }
}
