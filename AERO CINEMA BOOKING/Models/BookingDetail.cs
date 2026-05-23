using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AERO_CINEMA_BOOKING.Models
{
    public class BookingDetail
    {
        [Key]
        public int BookingDetailId { get; set; }

        [Required]
        public int BookingId { get; set; }

        [Required]
        public int SeatId { get; set; }

        [Required]
        [Range(0, 10000000, ErrorMessage = "Giá vé không hợp lệ")]
        public decimal Price { get; set; }

        [ForeignKey("BookingId")]
        public virtual Booking Booking { get; set; }

        [ForeignKey("SeatId")]
        public virtual Seat Seat { get; set; }
    }
}