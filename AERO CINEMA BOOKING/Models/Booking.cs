using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AERO_CINEMA_BOOKING.Models
{
    public class Booking
    {
        public Booking()
        {
            BookingDate = DateTime.Now;
            PaymentStatus = PaymentStatus.Unpaid;
            BookingStatus = BookingStatus.Pending;
            BookingCode = "BK" + DateTime.Now.ToString("yyyyMMddHHmmss");
            BookingDetails = new HashSet<BookingDetail>();
            Payments = new HashSet<Payment>();
        }

        [Key]
        public int BookingId { get; set; }

        [Required(ErrorMessage = "Người dùng không được để trống")]
        public int UserId { get; set; }

        [Required(ErrorMessage = "Suất chiếu không được để trống")]
        public int ShowtimeId { get; set; }

        [Required(ErrorMessage = "Mã đặt vé không được để trống")]
        [StringLength(50)]
        public string BookingCode { get; set; }

        public DateTime BookingDate { get; set; }

        [Required(ErrorMessage = "Tổng tiền không được để trống")]
        [Range(0, 100000000, ErrorMessage = "Tổng tiền không hợp lệ")]
        public decimal TotalAmount { get; set; }

        public PaymentStatus PaymentStatus { get; set; }

        public BookingStatus BookingStatus { get; set; }

        [ForeignKey("UserId")]
        public virtual User User { get; set; }

        [ForeignKey("ShowtimeId")]
        public virtual Showtime Showtime { get; set; }

        public virtual ICollection<BookingDetail> BookingDetails { get; set; }

        public virtual ICollection<Payment> Payments { get; set; }
    }
}