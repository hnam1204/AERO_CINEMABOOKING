using System;
using System.Data.Entity;
using System.Linq;
using System.Net;
using System.Web.Mvc;
using AERO_CINEMA_BOOKING.Models;

namespace AERO_CINEMA_BOOKING.Controllers
{
    public class BookingsController : Controller
    {
        private CinemaDbContext db = new CinemaDbContext();

        public ActionResult MyTickets()
        {
            if (Session["UserId"] == null)
            {
                return RedirectToAction("Login", "Account");
            }

            int userId = Convert.ToInt32(Session["UserId"]);

            var bookings = db.Bookings
                .Include(b => b.Showtime.Movie)
                .Include(b => b.Showtime.Room)
                .Include(b => b.BookingDetails.Select(d => d.Seat))
                .Where(b => b.UserId == userId)
                .OrderByDescending(b => b.BookingDate)
                .ToList();

            return View(bookings);
        }

        public ActionResult SelectSeats(int? showtimeId)
        {
            if (Session["UserId"] == null)
            {
                return RedirectToAction("Login", "Account");
            }

            if (showtimeId == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }

            var showtime = db.Showtimes
                .Include(s => s.Movie)
                .Include(s => s.Room)
                .FirstOrDefault(s => s.ShowtimeId == showtimeId.Value);

            if (showtime == null)
            {
                return HttpNotFound();
            }

            var seats = db.Seats
                .Where(s => s.RoomId == showtime.RoomId && s.Status == SeatStatus.Active)
                .OrderBy(s => s.SeatCode)
                .ToList();

            var bookedSeatIds = db.BookingDetails
                .Where(d => d.Booking.ShowtimeId == showtimeId.Value
                         && d.Booking.BookingStatus != BookingStatus.Cancelled)
                .Select(d => d.SeatId)
                .ToList();

            ViewBag.Showtime = showtime;
            ViewBag.BookedSeatIds = bookedSeatIds;

            return View(seats);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Confirm(int showtimeId, int[] seatIds)
        {
            if (Session["UserId"] == null)
            {
                return RedirectToAction("Login", "Account");
            }

            if (seatIds == null || seatIds.Length == 0)
            {
                TempData["Error"] = "Vui lòng chọn ít nhất một ghế.";
                return RedirectToAction("SelectSeats", new { showtimeId = showtimeId });
            }

            var showtime = db.Showtimes
                .Include(s => s.Room)
                .Include(s => s.Movie)
                .FirstOrDefault(s => s.ShowtimeId == showtimeId);

            if (showtime == null)
            {
                return HttpNotFound();
            }

            var bookedSeatIds = db.BookingDetails
                .Where(d => d.Booking.ShowtimeId == showtimeId
                         && d.Booking.BookingStatus != BookingStatus.Cancelled)
                .Select(d => d.SeatId)
                .ToList();

            bool hasBookedSeat = seatIds.Any(id => bookedSeatIds.Contains(id));

            if (hasBookedSeat)
            {
                TempData["Error"] = "Một số ghế đã có người đặt. Vui lòng chọn lại.";
                return RedirectToAction("SelectSeats", new { showtimeId = showtimeId });
            }

            int userId = Convert.ToInt32(Session["UserId"]);
            decimal totalAmount = showtime.Price * seatIds.Length;

            var booking = new Booking
            {
                UserId = userId,
                ShowtimeId = showtimeId,
                BookingCode = GenerateBookingCode(),
                BookingDate = DateTime.Now,
                TotalAmount = totalAmount,
                PaymentStatus = PaymentStatus.Unpaid,
                BookingStatus = BookingStatus.Confirmed
            };

            foreach (var seatId in seatIds)
            {
                booking.BookingDetails.Add(new BookingDetail
                {
                    SeatId = seatId,
                    Price = showtime.Price
                });
            }

            db.Bookings.Add(booking);
            db.SaveChanges();

            return RedirectToAction("Success", new { id = booking.BookingId });
        }

        public ActionResult Success(int? id)
        {
            if (Session["UserId"] == null)
            {
                return RedirectToAction("Login", "Account");
            }

            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }

            int userId = Convert.ToInt32(Session["UserId"]);

            var booking = db.Bookings
                .Include(b => b.Showtime.Movie)
                .Include(b => b.Showtime.Room)
                .Include(b => b.BookingDetails.Select(d => d.Seat))
                .FirstOrDefault(b => b.BookingId == id.Value && b.UserId == userId);

            if (booking == null)
            {
                return HttpNotFound();
            }

            return View(booking);
        }

        public ActionResult Details(int? id)
        {
            if (Session["UserId"] == null)
            {
                return RedirectToAction("Login", "Account");
            }

            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }

            int userId = Convert.ToInt32(Session["UserId"]);

            var booking = db.Bookings
                .Include(b => b.Showtime.Movie)
                .Include(b => b.Showtime.Room)
                .Include(b => b.BookingDetails.Select(d => d.Seat))
                .FirstOrDefault(b => b.BookingId == id.Value && b.UserId == userId);

            if (booking == null)
            {
                return HttpNotFound();
            }

            return View(booking);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Cancel(int id)
        {
            if (Session["UserId"] == null)
            {
                return RedirectToAction("Login", "Account");
            }

            int userId = Convert.ToInt32(Session["UserId"]);

            var booking = db.Bookings
                .Include(b => b.Showtime)
                .FirstOrDefault(b => b.BookingId == id && b.UserId == userId);

            if (booking == null)
            {
                return HttpNotFound();
            }

            DateTime showDateTime = booking.Showtime.ShowDate.Date + booking.Showtime.StartTime;

            if (showDateTime <= DateTime.Now)
            {
                TempData["Error"] = "Không thể hủy vé vì suất chiếu đã bắt đầu hoặc đã kết thúc.";
                return RedirectToAction("Details", new { id = id });
            }

            booking.BookingStatus = BookingStatus.Cancelled;
            db.SaveChanges();

            TempData["Success"] = "Hủy vé thành công.";

            return RedirectToAction("MyTickets");
        }

        private string GenerateBookingCode()
        {
            return "BK" + DateTime.Now.ToString("yyyyMMddHHmmss") + new Random().Next(100, 999);
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                db.Dispose();
            }

            base.Dispose(disposing);
        }
    }
}