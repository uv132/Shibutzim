using System.ComponentModel.DataAnnotations;
using System.Security.Cryptography;
using System.Text;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Shibutzim.Data;

namespace Shibutzim.Controllers
{
    public class AccountController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IWebHostEnvironment _env;
        private readonly IConfiguration _configuration;
        private readonly PasswordHasher<Candidate> _passwordHasher = new();

        public AccountController(
            ApplicationDbContext context,
            IWebHostEnvironment env,
            IConfiguration configuration)
        {
            _context = context;
            _env = env;
            _configuration = configuration;
        }

        [HttpGet]
        public IActionResult Login(string tab = "login", string? email = null)
        {
            ViewBag.ActiveTab = tab is "login" or "register" or "forgot" or "reset" ? tab : "login";
            ViewBag.ResetEmail = email;
            return View();
        }

        // 1. התחברות
        [HttpPost]
        [ActionName("Login")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> LoginPost(string email, string password)
        {
            ViewBag.ActiveTab = "login";
            ViewBag.LoginEmail = email;

            if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
            {
                ViewBag.Error = "נא להזין אימייל וסיסמה בבקשה.";
                return View("Login");
            }

            var normalizedEmail = email.Trim().ToLowerInvariant();
            var candidate = await _context.Candidates
                .FirstOrDefaultAsync(c => c.Email == normalizedEmail);

            if (candidate == null || string.IsNullOrEmpty(candidate.PasswordHash))
            {
                ViewBag.Error = "האימייל או הסיסמה שגויים.";
                return View("Login");
            }

            var result = _passwordHasher.VerifyHashedPassword(candidate, candidate.PasswordHash, password);
            if (result == PasswordVerificationResult.Failed)
            {
                ViewBag.Error = "האימייל או הסיסמה שגויים.";
                return View("Login");
            }

            if (result == PasswordVerificationResult.SuccessRehashNeeded)
            {
                candidate.PasswordHash = _passwordHasher.HashPassword(candidate, password);
                await _context.SaveChangesAsync();
            }

            HttpContext.Session.SetInt32("CandidateId", candidate.Id);
            HttpContext.Session.SetString("CandidateName", candidate.FullName);

            return RedirectToAction("Index", "Home");


            return RedirectToAction("Questionnaire", "Home", new { id = candidate.Id });
        
        }

        // 2. יצירת משתמש חדש (כולל אפשרות להרשמה כמורשה)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(
            string fullName,
            string email,
            string password,
            string confirmPassword,
            bool isAuthorized = false,
            string? authorizedCode = null)
        {
            ViewBag.ActiveTab = "register";
            ViewBag.RegisterFullName = fullName;
            ViewBag.RegisterEmail = email;
            ViewBag.RegisterIsAuthorized = isAuthorized;

            if (string.IsNullOrWhiteSpace(fullName) ||
                string.IsNullOrWhiteSpace(email) ||
                string.IsNullOrWhiteSpace(password))
            {
                ViewBag.Error = "נא למלא את כל השדות הנדרשים.";
                return View("Login");
            }

            var normalizedEmail = email.Trim().ToLowerInvariant();
            if (!new EmailAddressAttribute().IsValid(normalizedEmail))
            {
                ViewBag.Error = "כתובת האימייל אינה תקינה.";
                return View("Login");
            }

            if (password.Length < 8)
            {
                ViewBag.Error = "הסיסמה חייבת להכיל לפחות 8 תווים.";
                return View("Login");
            }

            if (password != confirmPassword)
            {
                ViewBag.Error = "הסיסמאות אינן תואמות.";
                return View("Login");
            }

            if (isAuthorized)
            {
                var expectedCode = _configuration["Auth:AuthorizedCode"];
                if (string.IsNullOrWhiteSpace(expectedCode))
                {
                    ViewBag.Error = "קוד המורשה אינו מוגדר במערכת (appsettings.json).";
                    return View("Login");
                }

                if (string.IsNullOrWhiteSpace(authorizedCode) ||
                    !TokenMatches(HashToken(expectedCode.Trim()), authorizedCode.Trim()))
                {
                    ViewBag.Error = "קוד מורשה שגוי. לא ניתן להירשם כמשתמש מורשה.";
                    return View("Login");
                }
            }

            if (await _context.Candidates.AnyAsync(c => c.Email == normalizedEmail))
            {
                ViewBag.Error = "כבר קיים חשבון הרשום עם כתובת האימייל הזו.";
                return View("Login");
            }

            var candidate = new Candidate
            {
                FullName = fullName.Trim(),
                Email = normalizedEmail,
                IsAuthorized = isAuthorized
            };
            candidate.PasswordHash = _passwordHasher.HashPassword(candidate, password);

            _context.Candidates.Add(candidate);
            await _context.SaveChangesAsync();

            HttpContext.Session.SetInt32("CandidateId", candidate.Id);
            HttpContext.Session.SetString("CandidateName", candidate.FullName);

            if (candidate.IsAuthorized)
            {
                HttpContext.Session.SetString("IsAuthorized", "true");
                return RedirectToAction("Inbox", "Home");
            }

            HttpContext.Session.Remove("IsAuthorized");
            return RedirectToAction("Questionnaire", "Home", new { id = candidate.Id });
        }

        // 3. שכחתי סיסמה — יצירת קוד איפוס בן 6 ספרות
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ForgotPassword(string email)
        {
            ViewBag.ActiveTab = "forgot";

            if (string.IsNullOrWhiteSpace(email))
            {
                ViewBag.Error = "נא להזין כתובת אימייל.";
                return View("Login");
            }

            var normalizedEmail = email.Trim().ToLowerInvariant();
            var candidate = await _context.Candidates
                .FirstOrDefaultAsync(c => c.Email == normalizedEmail);

            if (candidate != null)
            {
                var resetCode = RandomNumberGenerator.GetInt32(0, 1000000).ToString("D6");
                candidate.PasswordResetTokenHash = HashToken(resetCode);
                candidate.PasswordResetExpiry = DateTime.UtcNow.AddMinutes(15);
                candidate.PasswordResetFailedAttempts = 0;
                await _context.SaveChangesAsync();

                // בפיתוח מקומי (Visual Studio) מציגים את הקוד לבדיקה בלבד.
                // לפני העלאה לאוויר יש להסיר שורה זו ולשלוח את הקוד במייל (SMTP).
                if (_env.IsDevelopment())
                {
                    TempData["DevResetCode"] = resetCode;
                }
            }

            TempData["SuccessMessage"] = "אם קיים חשבון עם האימייל שהזנת, נשלח אליו קוד איפוס בן 6 ספרות (תקף ל-15 דקות).";
            return RedirectToAction(nameof(Login), new { tab = "reset", email = normalizedEmail });
        }

        // 4. איפוס סיסמה עם קוד בן 6 ספרות
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ResetPassword(
            string email,
            string resetCode,
            string newPassword,
            string confirmNewPassword)
        {
            ViewBag.ActiveTab = "reset";
            ViewBag.ResetEmail = email;

            if (string.IsNullOrWhiteSpace(email) ||
                string.IsNullOrWhiteSpace(resetCode) ||
                string.IsNullOrWhiteSpace(newPassword))
            {
                ViewBag.Error = "נא למלא אימייל, קוד איפוס וסיסמה חדשה.";
                return View("Login");
            }

            if (newPassword.Length < 8)
            {
                ViewBag.Error = "הסיסמה החדשה חייבת להכיל לפחות 8 תווים.";
                return View("Login");
            }

            if (newPassword != confirmNewPassword)
            {
                ViewBag.Error = "הסיסמאות החדשות אינן תואמות.";
                return View("Login");
            }

            var normalizedEmail = email.Trim().ToLowerInvariant();
            var candidate = await _context.Candidates
                .FirstOrDefaultAsync(c => c.Email == normalizedEmail);

            if (candidate == null ||
                !candidate.PasswordResetExpiry.HasValue ||
                candidate.PasswordResetExpiry.Value <= DateTime.UtcNow ||
                candidate.PasswordResetFailedAttempts >= 5)
            {
                ViewBag.Error = "קוד האיפוס לא תקין או שפג תוקפו. נסי לבקש קוד חדש.";
                return View("Login");
            }

            if (!TokenMatches(candidate.PasswordResetTokenHash, resetCode.Trim()))
            {
                candidate.PasswordResetFailedAttempts++;
                if (candidate.PasswordResetFailedAttempts >= 5)
                {
                    candidate.PasswordResetTokenHash = null;
                    candidate.PasswordResetExpiry = null;
                }
                await _context.SaveChangesAsync();

                ViewBag.Error = candidate.PasswordResetFailedAttempts >= 5
                    ? "חרגת ממספר הניסיונות. נא לבקש קוד איפוס חדש."
                    : "קוד האיפוס שגוי. נסי שוב.";
                return View("Login");
            }

            candidate.PasswordHash = _passwordHasher.HashPassword(candidate, newPassword);
            candidate.PasswordResetTokenHash = null;
            candidate.PasswordResetExpiry = null;
            candidate.PasswordResetFailedAttempts = 0;
            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = "הסיסמה עודכנה בהצלחה! כעת ניתן להתחבר עם הסיסמה החדשה.";
            return RedirectToAction(nameof(Login), new { tab = "login" });
        }

        // 5. התנתקות
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction(nameof(Login));
        }

        private static string HashToken(string token) =>
            Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(token)));

        private static bool TokenMatches(string? storedHash, string rawToken)
        {
            if (string.IsNullOrEmpty(storedHash)) return false;
            var computed = Encoding.UTF8.GetBytes(HashToken(rawToken));
            var stored = Encoding.UTF8.GetBytes(storedHash);
            return CryptographicOperations.FixedTimeEquals(computed, stored);
        }
    }
}