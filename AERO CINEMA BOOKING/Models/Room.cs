using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace AERO_CINEMA_BOOKING.Models
{
    public class Room
    {
        public Room()
        {
            Status = RoomStatus.Active;
            Seats = new HashSet<Seat>();
            Showtimes = new HashSet<Showtime>();
        }

        [Key]
        public int RoomId { get; set; }

        [Required(ErrorMessage = "Tên phòng không được để trống")]
        [StringLength(100)]
        public string RoomName { get; set; }

        [Range(1, 300, ErrorMessage = "Số lượng ghế không hợp lệ")]
        public int TotalSeats { get; set; }

        public RoomStatus Status { get; set; }

        public virtual ICollection<Seat> Seats { get; set; }

        public virtual ICollection<Showtime> Showtimes { get; set; }
    }
}