using System.ComponentModel.DataAnnotations;

namespace Movie_stream_API
{
    public class Genre
    {
        public int id { get; set; }
        [Required]
        [StringLength(40)]
        public string? name { get; set; }
    }
}
