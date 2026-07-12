using Microsoft.AspNetCore.Mvc;
using System.Text;
using System.Text.Json;
using TP.Recitales.Web.Models;

namespace TP.Recitales.Web.Controllers
{
    public class AuthController : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory;

        public AuthController(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }

        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Login(LoginViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var client = _httpClientFactory.CreateClient("ApiClient");

            var payload = new
            {
                userName = model.UserName,
                password = model.Password
            };

            var json = JsonSerializer.Serialize(payload);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            var response = await client.PostAsync("api/Users/login", content);

            if (!response.IsSuccessStatusCode)
            {
                ModelState.AddModelError("", "Usuario o contraseña incorrectos.");
                return View(model);
            }

            var responseBody = await response.Content.ReadAsStringAsync();
            var authResult = JsonSerializer.Deserialize<AuthResultDto>(responseBody, new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            });

            // Guardar el token y el username en la sesión
            HttpContext.Session.SetString("AccessToken", authResult.AccessToken);
            HttpContext.Session.SetString("RefreshToken", authResult.RefreshToken);
            HttpContext.Session.SetString("UserName", model.UserName);

            return RedirectToAction("Index", "Home");
        }

        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Login");
        }
    }

    public class AuthResultDto
    {
        public string AccessToken { get; set; }
        public string RefreshToken { get; set; }
    }
}