using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace AERO_CINEMA_BOOKING.Models
{
    public class Movie
    {
        public Movie()
        {
            CreatedAt = DateTime.Now;
            Status = MovieStatus.ComingSoon;
            MovieGenres = new HashSet<MovieGenre>();
            Showtimes = new HashSet<Showtime>();
        }

        [Key]
        public int MovieId { get; set; }

        [Required(ErrorMessage = "Tên phim không được để trống")]
        [StringLength(200)]
        public string Title { get; set; }

        [StringLength(3000)]
        public string Description { get; set; }

        [Required(ErrorMessage = "Thời lượng phim không được để trống")]
        [Range(1, 500, ErrorMessage = "Thời lượng phim không hợp lệ")]
        public int Duration { get; set; }

        [StringLength(100)]
        public string Director { get; set; }

        [StringLength(500)]
        public string Actors { get; set; }

        public DateTime ReleaseDate { get; set; }

        [StringLength(500)]
        public string PosterUrl { get; set; }

        [StringLength(500)]
        public string TrailerUrl { get; set; }

        public MovieStatus Status { get; set; }

        public DateTime CreatedAt { get; set; }

        public virtual ICollection<MovieGenre> MovieGenres { get; set; }

        public virtual ICollection<Showtime> Showtimes { get; set; }
    }
}