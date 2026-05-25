using System.ComponentModel.DataAnnotations;

namespace Movie_stream_API
{
    public class Movie
    {
        public int id { get; set; }
        [Required]
        [StringLength(100)]
        public string title { get; set; }
        [Required]
        public int releaseYear { get; set; }
        public int duration { get; set; }
        public double rating { get; set; }
        public int genreId { get; set; }
        public string poster { get; set; }
        [StringLength(500)]
        public string description { get; set; }
    }
}
