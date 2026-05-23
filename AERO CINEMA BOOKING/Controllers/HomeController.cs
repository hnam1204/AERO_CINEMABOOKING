using System;
using System.Data.Entity;
using System.Linq;
using System.Web.Mvc;
using AERO_CINEMA_BOOKING.Models;

namespace AERO_CINEMA_BOOKING.Controllers
{
    public class HomeController : Controller
    {
        private CinemaDbContext db = new CinemaDbContext();

        public ActionResult Index()
        {
            var nowShowingMovies = db.Movies
                .Include(m => m.MovieGenres.Select(mg => mg.Genre))
                .Where(m => m.Status == MovieStatus.NowShowing)
                .OrderByDescending(m => m.CreatedAt)
                .Take(8)
                .ToList();

            var comingSoonMovies = db.Movies
                .Include(m => m.MovieGenres.Select(mg => mg.Genre))
                .Where(m => m.Status == MovieStatus.ComingSoon)
                .OrderByDescending(m => m.ReleaseDate)
                .Take(8)
                .ToList();

            ViewBag.ComingSoonMovies = comingSoonMovies;

            return View(nowShowingMovies);
        }
        public ActionResult GioiThieu()
        {
            ViewBag.Title = "Giới thiệu";
            ViewBag.ActivePage = "GioiThieu";
            return View();
        }

        public ActionResult LienHe()
        {
            ViewBag.Title = "Liên hệ";
            ViewBag.ActivePage = "LienHe";
            return View();
        }

        [HttpPost]
        public ActionResult LienHe(string name, string email, string phone, string message)
        {
            TempData["Success"] = "Cảm ơn bạn đã liên hệ. Chúng tôi sẽ phản hồi sớm nhất!";
            return RedirectToAction("LienHe");
        }

        public ActionResult DieuKhoanChung()
        {
            ViewBag.Title = "Điều khoản chung";
            ViewBag.ActivePage = "DieuKhoanChung";
            return View();
        }

        public ActionResult ChinhSachThanhToan()
        {
            ViewBag.Title = "Chính sách thanh toán";
            ViewBag.ActivePage = "ChinhSachThanhToan";
            return View();
        }

        public ActionResult ChinhSachBaoMat()
        {
            ViewBag.Title = "Chính sách bảo mật";
            ViewBag.ActivePage = "ChinhSachBaoMat";
            return View();
        }

        public ActionResult CauHoiThuongGap()
        {
            ViewBag.Title = "Các câu hỏi thường gặp";
            ViewBag.ActivePage = "CauHoiThuongGap";
            return View();
        }
        public ActionResult UuDai()
        {
            ViewBag.Title = "Ưu đãi";
            return View();
        }

        public ActionResult UuDaiChiTiet(string slug)
        {
            if (string.IsNullOrWhiteSpace(slug))
            {
                return RedirectToAction("UuDai");
            }

            ViewBag.Slug = slug;

            return View();
        }
        public ActionResult DichVu()
        {
            ViewBag.Title = "Dịch vụ";
            return View();
        }
        public ActionResult ThanhVien()
        {
            ViewBag.Title = "Thành viên";
            return View();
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