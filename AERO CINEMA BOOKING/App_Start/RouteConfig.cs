using System.Web.Mvc;
using System.Web.Routing;

namespace AERO_CINEMA_BOOKING
{
    public class RouteConfig
    {
        public static void RegisterRoutes(RouteCollection routes)
        {
            routes.IgnoreRoute("{resource}.axd/{*pathInfo}");

            // Trang chi tiết lịch chiếu từng rạp
            // Ví dụ: /lich-chieu/dcine-ben-thanh-2
            // Ví dụ: /lich-chieu/dcine-quy-nhon
            routes.MapRoute(
                name: "LichChieuRap",
                url: "lich-chieu/{slug}",
                defaults: new { controller = "Showtimes", action = "CinemaDetail" }
            );

            // Trang danh sách cụm rạp / lịch chiếu
            // URL: /lich-chieu
            routes.MapRoute(
                name: "LichChieu",
                url: "lich-chieu",
                defaults: new { controller = "Showtimes", action = "Index" }
            );

            // Trang giới thiệu
            // URL: /gioi-thieu
            routes.MapRoute(
                name: "GioiThieu",
                url: "gioi-thieu",
                defaults: new { controller = "Home", action = "GioiThieu" }
            );
            routes.MapRoute(
                name: "UuDaiChiTiet",
                url: "uu-dai/{slug}",
                defaults: new { controller = "Home", action = "UuDaiChiTiet" }
            );

            routes.MapRoute(
                name: "UuDai",
                url: "uu-dai",
                defaults: new { controller = "Home", action = "UuDai" }
            );
            routes.MapRoute(
            name: "DichVu",
            url: "dich-vu",
            defaults: new { controller = "Home", action = "DichVu" }
             );
            // Trang liên hệ
            // URL: /lien-he
            routes.MapRoute(
                name: "LienHe",
                url: "lien-he",
                defaults: new { controller = "Home", action = "LienHe" }
            );

            // Điều khoản chung
            // URL: /dieu-khoan-chung
            routes.MapRoute(
                name: "DieuKhoanChung",
                url: "dieu-khoan-chung",
                defaults: new { controller = "Home", action = "DieuKhoanChung" }
            );

            // Chính sách thanh toán
            // URL: /chinh-sach-thanh-toan
            routes.MapRoute(
                name: "ChinhSachThanhToan",
                url: "chinh-sach-thanh-toan",
                defaults: new { controller = "Home", action = "ChinhSachThanhToan" }
            );

            // Chính sách bảo mật
            // URL: /chinh-sach-bao-mat
            routes.MapRoute(
                name: "ChinhSachBaoMat",
                url: "chinh-sach-bao-mat",
                defaults: new { controller = "Home", action = "ChinhSachBaoMat" }
            );

            // Câu hỏi thường gặp
            // URL: /cau-hoi-thuong-gap
            routes.MapRoute(
                name: "CauHoiThuongGap",
                url: "cau-hoi-thuong-gap",
                defaults: new { controller = "Home", action = "CauHoiThuongGap" }
            );
            routes.MapRoute(
            name: "ThanhVien",
            url: "thanh-vien",
            defaults: new { controller = "Home", action = "ThanhVien" }
             );
            // Route mặc định, luôn để cuối cùng
            routes.MapRoute(
                name: "Default",
                url: "{controller}/{action}/{id}",
                defaults: new
                {
                    controller = "Home",
                    action = "Index",
                    id = UrlParameter.Optional
                }
            );
        }
    }
}