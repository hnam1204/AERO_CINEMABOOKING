namespace AERO_CINEMA_BOOKING.Models
{
    public enum UserRole
    {
        Customer = 1,
        Admin = 2
    }

    public enum UserStatus
    {
        Active = 1,
        Locked = 2
    }

    public enum MovieStatus
    {
        ComingSoon = 1,
        NowShowing = 2,
        Stopped = 3
    }

    public enum RoomStatus
    {
        Active = 1,
        Maintenance = 2,
        Inactive = 3
    }

    public enum SeatType
    {
        Normal = 1,
        Vip = 2,
        Couple = 3
    }

    public enum SeatStatus
    {
        Active = 1,
        Maintenance = 2,
        Inactive = 3
    }

    public enum ShowtimeStatus
    {
        Available = 1,
        SoldOut = 2,
        Finished = 3,
        Cancelled = 4
    }

    public enum BookingStatus
    {
        Pending = 1,
        Confirmed = 2,
        Cancelled = 3,
        Used = 4,
        Expired = 5
    }

    public enum PaymentStatus
    {
        Unpaid = 1,
        Paid = 2,
        Refunded = 3,
        Failed = 4
    }

    public enum PaymentMethod
    {
        Cash = 1,
        VNPay = 2,
        Momo = 3,
        Paypal = 4
    }
}