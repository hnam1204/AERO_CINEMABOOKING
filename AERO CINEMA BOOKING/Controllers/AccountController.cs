using System;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Web.Mvc;
using AERO_CINEMA_BOOKING.Models;

namespace AERO_CINEMA_BOOKING.Controllers
{
    public class AccountController : Controller
    {
        private readonly CinemaDbContext db = new CinemaDbContext();

        // GET: /Account/Login
        public ActionResult Login()
        {
            if (Session["UserId"] != null)
            {
                return RedirectToAction("Index", "Home");
            }

            ViewBag.Title = "Đăng nhập";
            return View();
        }

        // POST: /Account/Login
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Login(string email, string password)
        {
            ViewBag.Title = "Đăng nhập";

            email = email != null ? email.Trim() : "";
            password = password != null ? password.Trim() : "";

            if (string.IsNullOrWhiteSpace(email))
            {
                ViewBag.Error = "Vui lòng nhập email.";
                return View();
            }

            if (string.IsNullOrWhiteSpace(password))
            {
                ViewBag.Error = "Vui lòng nhập mật khẩu.";
                return View();
            }

            string passwordHash = HashPassword(password);

            var user = db.Users.FirstOrDefault(x =>
                x.Email.ToLower() == email.ToLower() &&
                x.PasswordHash == passwordHash &&
                x.Status == UserStatus.Active
            );

            if (user == null)
            {
                ViewBag.Error = "Email hoặc mật khẩu không đúng.";
                return View();
            }

            Session["UserId"] = user.UserId;
            Session["FullName"] = user.FullName;
            Session["Email"] = user.Email;
            Session["Role"] = user.Role.ToString();

            TempData["Success"] = "Đăng nhập thành công.";

            return RedirectToAction("Index", "Home");
        }

        // GET: /Account/Register
        public ActionResult Register()
        {
            if (Session["UserId"] != null)
            {
                return RedirectToAction("Index", "Home");
            }

            ViewBag.Title = "Đăng ký";
            return View();
        }

        // POST: /Account/Register
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Register(
            string fullName,
            string email,
            string phone,
            string password,
            string confirmPassword)
        {
            ViewBag.Title = "Đăng ký";

            fullName = fullName != null ? fullName.Trim() : "";
            email = email != null ? email.Trim() : "";
            phone = phone != null ? phone.Trim() : "";
            password = password != null ? password.Trim() : "";
            confirmPassword = confirmPassword != null ? confirmPassword.Trim() : "";

            if (string.IsNullOrWhiteSpace(fullName))
            {
                ViewBag.Error = "Vui lòng nhập họ tên.";
                return View();
            }

            if (string.IsNullOrWhiteSpace(email))
            {
                ViewBag.Error = "Vui lòng nhập email.";
                return View();
            }

            if (!IsValidEmail(email))
            {
                ViewBag.Error = "Email không hợp lệ.";
                return View();
            }

            if (string.IsNullOrWhiteSpace(password))
            {
                ViewBag.Error = "Vui lòng nhập mật khẩu.";
                return View();
            }

            if (password.Length < 6)
            {
                ViewBag.Error = "Mật khẩu phải có ít nhất 6 ký tự.";
                return View();
            }

            if (password != confirmPassword)
            {
                ViewBag.Error = "Xác nhận mật khẩu không khớp.";
                return View();
            }

            bool emailExists = db.Users.Any(x => x.Email.ToLower() == email.ToLower());

            if (emailExists)
            {
                ViewBag.Error = "Email này đã được sử dụng.";
                return View();
            }

            var user = new User
            {
                FullName = fullName,
                Email = email,
                Phone = phone,
                PasswordHash = HashPassword(password),
                Role = UserRole.Customer,
                Status = UserStatus.Active,
                CreatedAt = DateTime.Now
            };

            db.Users.Add(user);
            db.SaveChanges();

            TempData["Success"] = "Đăng ký tài khoản thành công. Vui lòng đăng nhập.";

            return RedirectToAction("Login", "Account");
        }

        // GET: /Account/ForgotPassword
        public ActionResult ForgotPassword()
        {
            if (Session["UserId"] != null)
            {
                return RedirectToAction("Index", "Home");
            }

            ViewBag.Title = "Quên mật khẩu";
            return View();
        }

        // POST: /Account/ForgotPassword
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult ForgotPassword(
            string email,
            string newPassword,
            string confirmPassword)
        {
            ViewBag.Title = "Quên mật khẩu";

            email = email != null ? email.Trim() : "";
            newPassword = newPassword != null ? newPassword.Trim() : "";
            confirmPassword = confirmPassword != null ? confirmPassword.Trim() : "";

            if (string.IsNullOrWhiteSpace(email))
            {
                ViewBag.Error = "Vui lòng nhập email.";
                return View();
            }

            if (!IsValidEmail(email))
            {
                ViewBag.Error = "Email không hợp lệ.";
                return View();
            }

            if (string.IsNullOrWhiteSpace(newPassword))
            {
                ViewBag.Error = "Vui lòng nhập mật khẩu mới.";
                return View();
            }

            if (newPassword.Length < 6)
            {
                ViewBag.Error = "Mật khẩu mới phải có ít nhất 6 ký tự.";
                return View();
            }

            if (newPassword != confirmPassword)
            {
                ViewBag.Error = "Xác nhận mật khẩu không khớp.";
                return View();
            }

            var user = db.Users.FirstOrDefault(x =>
                x.Email.ToLower() == email.ToLower() &&
                x.Status == UserStatus.Active
            );

            if (user == null)
            {
                ViewBag.Error = "Không tìm thấy tài khoản với email này.";
                return View();
            }

            user.PasswordHash = HashPassword(newPassword);
            db.SaveChanges();

            TempData["Success"] = "Đổi mật khẩu thành công. Vui lòng đăng nhập lại.";

            return RedirectToAction("Login", "Account");
        }

        // GET: /Account/Profile
        public ActionResult Profile()
        {
            if (Session["UserId"] == null)
            {
                return RedirectToAction("Login", "Account");
            }

            int userId = Convert.ToInt32(Session["UserId"]);

            var user = db.Users.FirstOrDefault(x => x.UserId == userId);

            if (user == null)
            {
                Session.Clear();
                Session.Abandon();
                return RedirectToAction("Login", "Account");
            }

            ViewBag.Title = "Tài khoản";
            return View(user);
        }

        // GET: /Account/Logout
        public ActionResult Logout()
        {
            Session.Clear();
            Session.Abandon();

            TempData["Success"] = "Bạn đã đăng xuất thành công.";

            return RedirectToAction("Login", "Account");
        }

        private string HashPassword(string password)
        {
            using (SHA256 sha256 = SHA256.Create())
            {
                byte[] bytes = Encoding.UTF8.GetBytes(password);
                byte[] hashBytes = sha256.ComputeHash(bytes);

                StringBuilder builder = new StringBuilder();

                foreach (byte b in hashBytes)
                {
                    builder.Append(b.ToString("x2"));
                }

                return builder.ToString();
            }
        }

        private bool IsValidEmail(string email)
        {
            try
            {
                var mailAddress = new System.Net.Mail.MailAddress(email);
                return mailAddress.Address == email;
            }
            catch
            {
                return false;
            }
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