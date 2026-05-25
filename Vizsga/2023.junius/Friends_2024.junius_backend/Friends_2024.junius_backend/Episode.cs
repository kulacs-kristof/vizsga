using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace Friends_2024.junius_backend
{
    public class Episode
    {
        public int id { get; set; }
        [StringLength(150)]
        public string url { get; set; }
        [StringLength(100)]
        [Required]
        public string name { get; set; }
        public int seasonId { get; set; }
        public int number { get; set; }
        public DateTime airstamp { get; set; }
        public int runtime { get; set; }
        [DefaultValue("https://bgs.jedlik.eu/no_image.png")]
        public string image_medium { get; set; }
        [DefaultValue("https://bgs.jedlik.eu/no_image.png")]
        public string image_original { get; set; }
        [StringLength(500)]
        public string summary { get; set; }
    }
}
