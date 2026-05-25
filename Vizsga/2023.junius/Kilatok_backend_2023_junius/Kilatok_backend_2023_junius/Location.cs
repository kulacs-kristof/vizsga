using System.ComponentModel.DataAnnotations;

namespace Kilatok_backend_2023_junius
{
    public class Location
    {
        [Required]
        public int id { get; set; }
        [Required]
        [StringLength(30)]
        public string locationName { get; set; }
    }
}
