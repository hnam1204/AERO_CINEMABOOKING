using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AERO_CINEMA_BOOKING.Models
{
    public class Seat
    {
        public Seat()
        {
            SeatType = SeatType.Normal;
            Status = SeatStatus.Active;
            BookingDetails = new HashSet<BookingDetail>();
        }

        [Key]
        public int SeatId { get; set; }

        [Required]
        public int RoomId { get; set; }

        [Required(ErrorMessage = "Mã ghế không được để trống")]
        [StringLength(10)]
        public string SeatCode { get; set; }

        public SeatType SeatType { get; set; }

        public SeatStatus Status { get; set; }

        [ForeignKey("RoomId")]
        public virtual Room Room { get; set; }

        public virtual ICollection<BookingDetail> BookingDetails { get; set; }
    }
}