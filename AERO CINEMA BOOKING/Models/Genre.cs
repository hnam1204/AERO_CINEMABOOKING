using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace AERO_CINEMA_BOOKING.Models
{
    public class Genre
    {
        public Genre()
        {
            MovieGenres = new HashSet<MovieGenre>();
        }

        [Key]
        public int GenreId { get; set; }

        [Required(ErrorMessage = "Tên thể loại không được để trống")]
        [StringLength(100)]
        public string GenreName { get; set; }

        public virtual ICollection<MovieGenre> MovieGenres { get; set; }
    }
}