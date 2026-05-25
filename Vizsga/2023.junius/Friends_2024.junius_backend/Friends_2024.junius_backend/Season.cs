using System.ComponentModel.DataAnnotations;

namespace Friends_2024.junius_backend
{
    public class Season
    {
        public int id { get; set; }
        [StringLength(10)]
        [Required]
        public string season { get; set; }
        [StringLength(9)]
        [Required]
        public string years { get; set; }
    }
}
