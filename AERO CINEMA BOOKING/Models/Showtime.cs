using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AERO_CINEMA_BOOKING.Models
{
    public class Showtime
    {
        public Showtime()
        {
            Status = ShowtimeStatus.Available;
            Bookings = new HashSet<Booking>();
        }

        [Key]
        public int ShowtimeId { get; set; }

        [Required]
        public int MovieId { get; set; }

        [Required]
        public int RoomId { get; set; }

        [Required(ErrorMessage = "Ngày chiếu không được để trống")]
        public DateTime ShowDate { get; set; }

        [Required(ErrorMessage = "Giờ bắt đầu không được để trống")]
        public TimeSpan StartTime { get; set; }

        [Required(ErrorMessage = "Giờ kết thúc không được để trống")]
        public TimeSpan EndTime { get; set; }

        [Required(ErrorMessage = "Giá vé không được để trống")]
        [Range(0, 10000000, ErrorMessage = "Giá vé không hợp lệ")]
        public decimal Price { get; set; }

        public ShowtimeStatus Status { get; set; }

        [ForeignKey("MovieId")]
        public virtual Movie Movie { get; set; }

        [ForeignKey("RoomId")]
        public virtual Room Room { get; set; }

        public virtual ICollection<Booking> Bookings { get; set; }
    }
}