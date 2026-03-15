using Microsoft.AspNetCore.Mvc;
using ShoppingEntities.Repositories;

namespace ShoppingSystem.Controllers
{
    public class AccountController : Controller
    {
        private readonly IRepository<ShoppingEntities.Entities.AppUser> _userRepository;

        private const string ADMIN_EMAIL = "admin@example.com";
        private const string ADMIN_PASSWORD = "admin123";

        public AccountController(IRepository<ShoppingEntities.Entities.AppUser> userRepository)
        {
            _userRepository = userRepository;
        }

        public IActionResult Login()
        {
            return View();
        }

        // Login POST
        [HttpPost]
        public async Task<IActionResult> Login(string email, string password)
        {

            if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
            {
                ViewBag.Message = "Email and password are required.";
                return View();
            }

            try
            {
                if (email == ADMIN_EMAIL && password == ADMIN_PASSWORD)
                {
                    HttpContext.Session.SetString("UserId", "admin");
                    HttpContext.Session.SetString("UserEmail", email);
                    HttpContext.Session.SetString("UserName", "Admin");
                    HttpContext.Session.SetString("IsAdmin", "true");

                    return RedirectToAction("Products", "Admin");  
                }

                var allUsers = await _userRepository.GetAllAsync();

                var user = allUsers.FirstOrDefault(u => u.Email.ToLower() == email.ToLower());

                if (user != null)
                {
                    HttpContext.Session.SetString("UserId", user.Id.ToString());
                    HttpContext.Session.SetString("UserEmail", user.Email);
                    HttpContext.Session.SetString("UserName", user.FullName);
                    HttpContext.Session.SetString("IsAdmin", "false");
                    var verifyId = HttpContext.Session.GetString("UserId");
                    var verifyEmail = HttpContext.Session.GetString("UserEmail");
                    var verifyName = HttpContext.Session.GetString("UserName");
                    return RedirectToAction("Index", "Home");
                }
                else
                {
                    ViewBag.Message = "Invalid email or password.";
                    return View();
                }
            }
            catch (Exception ex)
            { 
                ViewBag.Message = $"Error: {ex.Message}";
                return View();
            }
        }

        public IActionResult Register()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Register(string fullName, string email, string password, string confirmPassword)
        {

            if (string.IsNullOrWhiteSpace(fullName) || string.IsNullOrWhiteSpace(email))
            {
                ViewBag.Message = "Full name and email are required.";
                return View();
            }

            if (password != confirmPassword)
            {
                ViewBag.Message = "Passwords do not match.";
                return View();
            }

            try
            {
                var allUsers = await _userRepository.GetAllAsync();
                if (allUsers.Any(u => u.Email.ToLower() == email.ToLower()))
                {
                    ViewBag.Message = "Email already registered.";
                    return View();
                }

                var newUser = new ShoppingEntities.Entities.AppUser
                {
                    Id = Guid.NewGuid().ToString(),
                    Email = email,
                    FullName = fullName
                };

                await _userRepository.AddAsync(newUser);
                await _userRepository.SaveAsync();

                // Auto-login
                HttpContext.Session.SetString("UserId", newUser.Id.ToString());
                HttpContext.Session.SetString("UserEmail", newUser.Email);
                HttpContext.Session.SetString("UserName", newUser.FullName);
                HttpContext.Session.SetString("IsAdmin", "false");
                return RedirectToAction("Index", "Home");
            }
            catch (Exception ex)
            {
                ViewBag.Message = $"Registration failed: {ex.Message}";
                return View();
            }
        }

        // Logout
        public IActionResult Logout()
        {
            HttpContext.Session.Remove("UserId");
            HttpContext.Session.Remove("UserEmail");
            HttpContext.Session.Remove("UserName");
            HttpContext.Session.Remove("IsAdmin");
            return RedirectToAction("Index", "Home");
        }
    }
}
