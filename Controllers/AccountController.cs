using EmployeeLeaveManagement.DTOs.Auth;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;

namespace EmployeeLeaveManagement.Controllers
{
    public class AccountController : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly IConfiguration _configuration;

        public AccountController(IHttpClientFactory httpClientFactory, IConfiguration config)
        {
            _httpClientFactory = httpClientFactory;
            _configuration = config;
        }

        [HttpGet]
        public IActionResult Login() => View();

        [HttpPost]
        public async Task<IActionResult> Login(LoginDto dto)
        {
            // Call your existing API login endpoint internally
            var client = _httpClientFactory.CreateClient();
            var response = await client.PostAsJsonAsync(
                $"{Request.Scheme}://{Request.Host}/api/auth/login", dto);

            if (!response.IsSuccessStatusCode)
            {
                ViewBag.Error = "Invalid username or password";
                return View(dto);
            }

            var result = await response.Content.ReadFromJsonAsync<LoginResponseDto>();

            // Store JWT in a secure HttpOnly cookie
            //            Response.Cookies.Append("jwt", result!.Token, new CookieOptions
            //            {
            //                HttpOnly = true,
            //                Secure = false, // set true in production (HTTPS)
            //                SameSite = SameSiteMode.Strict,
            //                Expires = DateTimeOffset.UtcNow.AddHours(1)
            //            });

            //            // Also sign in with cookie auth so [Authorize] works on MVC controllers
            //            var handler = new JwtSecurityTokenHandler();
            //            var jwt = handler.ReadJwtToken(result.Token);
            //            var claims = jwt.Claims.ToList();

            //            //var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
            //            var identity = new ClaimsIdentity(
            //    claims,
            //    CookieAuthenticationDefaults.AuthenticationScheme,
            //    ClaimTypes.Name,
            //    ClaimTypes.Role 
            //);
            //            var principal = new ClaimsPrincipal(identity);
            //            await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, principal);

            //            var role = result.Role;
            //            return (role == "Admin" || role == "HR")
            //                ? RedirectToAction("Dashboard", "Admin")
            //                : RedirectToAction("Dashboard", "Employee");
            //        }
            var handler = new JwtSecurityTokenHandler();
            var jwt = handler.ReadJwtToken(result!.Token);

            var claims = new List<Claim>
                {
                    new Claim(ClaimTypes.Name, jwt.Claims.First(c => c.Type == "unique_name").Value),
                    new Claim(ClaimTypes.Role, jwt.Claims.First(c => c.Type == "role").Value)
                };

            var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
            var principal = new ClaimsPrincipal(identity);

            // Sign in with cookie
            await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, principal);
            foreach (var claim in principal.Claims)
            {
                Console.WriteLine($"{claim.Type} = {claim.Value}");
            }
            // Redirect based on role
            return (result.Role == "Admin" || result.Role == "HR")
                ? RedirectToAction("Dashboard", "Admin")
                : RedirectToAction("Dashboard", "Employee");
        }

        [HttpGet]
        public IActionResult Register() => View();

        [HttpPost]
        public async Task<IActionResult> Register(RegisterRequestDto dto)
        {
            var client = _httpClientFactory.CreateClient();
            var response = await client.PostAsJsonAsync(
                $"{Request.Scheme}://{Request.Host}/api/auth/register", dto);

            if (!response.IsSuccessStatusCode)
            {
                ViewBag.Error = "Registration failed. Username may already exist.";
                return View(dto);
            }

            TempData["Success"] = "Account created! Please login.";
            return RedirectToAction("Login");
        }

        public async Task<IActionResult> Logout()
        {
            Response.Cookies.Delete("jwt");
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return RedirectToAction("Login");
        }
    }

    //// Local DTO for deserializing login response
    //public class LoginResponseDto
    //{
    //    public string Token { get; set; } = string.Empty;
    //    public string Role { get; set; } = string.Empty;
    //}
}