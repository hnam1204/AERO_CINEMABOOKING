using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AERO_CINEMA_BOOKING.Models
{
    public class Payment
    {
        public Payment()
        {
            PaymentMethod = PaymentMethod.Cash;
            PaymentStatus = PaymentStatus.Unpaid;
        }

        [Key]
        public int PaymentId { get; set; }

        [Required]
        public int BookingId { get; set; }

        public PaymentMethod PaymentMethod { get; set; }

        [Required]
        [Range(0, 100000000, ErrorMessage = "Số tiền thanh toán không hợp lệ")]
        public decimal Amount { get; set; }

        public DateTime? PaymentDate { get; set; }

        public PaymentStatus PaymentStatus { get; set; }

        [ForeignKey("BookingId")]
        public virtual Booking Booking { get; set; }
    }
}