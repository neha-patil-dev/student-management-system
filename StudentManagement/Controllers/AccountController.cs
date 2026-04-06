using Azure;
using Microsoft.AspNetCore.Mvc;
using StudentManagement.Models;

namespace StudentManagement.Controllers
{
    public class AccountController : Controller
    {
        public IActionResult Login()
        {
            return View();
        }

        public IActionResult Register()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Register(User user)
        {
            using (var client = new HttpClient())
            {
                var baseUrl = $"{Request.Scheme}://{Request.Host}/";
                client.BaseAddress = new Uri(baseUrl);

                var response = await client.PostAsJsonAsync("api/auth/register", user);

                if (response.IsSuccessStatusCode)
                {
                    ViewBag.Message = "Registration Successful!";
                    return View();
                }
                else
                {
                    var error = await response.Content.ReadAsStringAsync(); 
                    ViewBag.Message = "API Error: " + error;
                    return View(user);
                }
            }
        }
        [HttpPost]
        public async Task<IActionResult> Login(User user)
        {
            using (var client = new HttpClient())
            {
                var baseUrl = $"{Request.Scheme}://{Request.Host}/";
                client.BaseAddress = new Uri(baseUrl);

                var response = await client.PostAsJsonAsync("api/auth/login", user);

                if (response.IsSuccessStatusCode)
                {
                    var result = await response.Content.ReadFromJsonAsync<TokenResponse>();

                    string token = result.Token; 

                    HttpContext.Session.SetString("JWToken", token);

                    return RedirectToAction("Index", "StudentUI");
                }
                else
                {
                    var error = await response.Content.ReadAsStringAsync();
                    ViewBag.Message = error;
                    return View(user);
                }
            }
        }
    }
}
