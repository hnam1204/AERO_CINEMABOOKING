using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace AERO_CINEMA_BOOKING.Models
{
    public class User
    {
        public User()
        {
            CreatedAt = DateTime.Now;
            Role = UserRole.Customer;
            Status = UserStatus.Active;
            Bookings = new HashSet<Booking>();
        }

        [Key]
        public int UserId { get; set; }

        [Required(ErrorMessage = "Họ tên không được để trống")]
        [StringLength(100)]
        public string FullName { get; set; }

        [Required(ErrorMessage = "Email không được để trống")]
        [StringLength(150)]
        [EmailAddress(ErrorMessage = "Email không hợp lệ")]
        public string Email { get; set; }

        [Required(ErrorMessage = "Mật khẩu không được để trống")]
        [StringLength(255)]
        public string PasswordHash { get; set; }

        [StringLength(20)]
        public string Phone { get; set; }

        public UserRole Role { get; set; }

        public UserStatus Status { get; set; }

        public DateTime CreatedAt { get; set; }

        public virtual ICollection<Booking> Bookings { get; set; }
    }
}