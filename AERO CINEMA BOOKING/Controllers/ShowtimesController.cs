using System.Collections.Generic;
using System.Web.Mvc;

namespace AERO_CINEMA_BOOKING.Controllers
{
    public class ShowtimesController : Controller
    {
        public ActionResult Index()
        {
            ViewBag.Title = "Lịch chiếu";
            return View();
        }

        public ActionResult CinemaDetail(string slug)
        {
            if (string.IsNullOrWhiteSpace(slug))
            {
                return RedirectToAction("Index");
            }

            var cinema = GetCinemaBySlug(slug);

            if (cinema == null)
            {
                return HttpNotFound();
            }

            ViewBag.Title = "Lịch chiếu - " + cinema.Name;
            ViewBag.Cinema = cinema;

            return View();
        }

        private CinemaInfo GetCinemaBySlug(string slug)
        {
            var cinemas = new List<CinemaInfo>
            {
                new CinemaInfo
                {
                    Slug = "dcine-ben-thanh-2",
                    Name = "AERO CINE Bến Thành",
                    Hotline = "086.876.0420",
                    Address = "Số 6, Mạc Đĩnh Chi, Q.1, TP. Hồ Chí Minh"
                },
                new CinemaInfo
                {
                    Slug = "dcine-soc-trang",
                    Name = "AERO CINE Sóc Trăng",
                    Hotline = "0299.3895.888",
                    Address = "Tầng 7 Ánh Quang Plaza, 9 Tôn Đức Thắng, Phường 6, Sóc Trăng"
                },
                new CinemaInfo
                {
                    Slug = "dcine-quy-nhon",
                    Name = "AERO CINE Quy Nhơn",
                    Hotline = "0256.222.6666",
                    Address = "312 Phan Bội Châu, Thành phố Quy Nhơn, Bình Định"
                },
                new CinemaInfo
                {
                    Slug = "dcine-bac-lieu",
                    Name = "AERO CINE Bạc Liêu",
                    Hotline = "0947.798.522",
                    Address = "TTTM Plaza Bạc Liêu, số 7A Trần Phú, Phường Bạc Liêu"
                },
                new CinemaInfo
                {
                    Slug = "dcine-hong-ngu",
                    Name = "AERO CINE Hồng Ngự",
                    Hotline = "078.885.6745",
                    Address = "245-247-249 Lê Hồng Phong, Hồng Ngự, Đồng Tháp"
                }
            };

            return cinemas.Find(x => x.Slug == slug);
        }
    }

    public class CinemaInfo
    {
        public string Slug { get; set; }
        public string Name { get; set; }
        public string Hotline { get; set; }
        public string Address { get; set; }
    }
}