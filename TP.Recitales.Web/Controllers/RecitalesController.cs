using Microsoft.AspNetCore.Mvc;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using TP.Recitales.Web.Models;

namespace TP.Recitales.Web.Controllers
{
    public class RecitalesController : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory;

        public RecitalesController(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }

        // Arma un HttpClient con el token JWT ya cargado, o null si no hay sesión
        private HttpClient GetClienteAutenticado(out IActionResult redirect)
        {
            redirect = null;
            var token = HttpContext.Session.GetString("AccessToken");
            if (string.IsNullOrEmpty(token))
            {
                redirect = RedirectToAction("Login", "Auth");
                return null;
            }

            var client = _httpClientFactory.CreateClient("ApiClient");
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
            return client;
        }

        // GET: Recitales
        public async Task<IActionResult> Index()
        {
            var client = GetClienteAutenticado(out var redirect);
            if (client == null) return redirect;

            var response = await client.GetAsync("api/Recitales");

            if (!response.IsSuccessStatusCode)
            {
                ViewBag.Error = "No se pudieron cargar los recitales (verificá tus privilegios).";
                return View(new List<RecitalViewModel>());
            }

            var json = await response.Content.ReadAsStringAsync();
            var recitales = JsonSerializer.Deserialize<List<RecitalViewModel>>(json, new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            });

            return View(recitales);
        }

        // GET: Recitales/Create
        public IActionResult Create()
        {
            var token = HttpContext.Session.GetString("AccessToken");
            if (string.IsNullOrEmpty(token)) return RedirectToAction("Login", "Auth");

            return View();
        }

        // POST: Recitales/Create
        [HttpPost]
        public async Task<IActionResult> Create(RecitalViewModel model)
        {
            if (!ModelState.IsValid) return View(model);

            var client = GetClienteAutenticado(out var redirect);
            if (client == null) return redirect;

            var json = JsonSerializer.Serialize(model);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            var response = await client.PostAsync("api/Recitales", content);

            if (!response.IsSuccessStatusCode)
            {
                ModelState.AddModelError("", "No se pudo crear el recital (verificá tus privilegios).");
                return View(model);
            }

            return RedirectToAction("Index");
        }

        // GET: Recitales/Edit/5
        public async Task<IActionResult> Edit(int id)
        {
            var client = GetClienteAutenticado(out var redirect);
            if (client == null) return redirect;

            var response = await client.GetAsync($"api/Recitales/{id}");
            if (!response.IsSuccessStatusCode) return NotFound();

            var json = await response.Content.ReadAsStringAsync();
            var recital = JsonSerializer.Deserialize<RecitalViewModel>(json, new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            });

            return View(recital);
        }

        // POST: Recitales/Edit/5
        [HttpPost]
        public async Task<IActionResult> Edit(int id, RecitalViewModel model)
        {
            if (!ModelState.IsValid) return View(model);

            var client = GetClienteAutenticado(out var redirect);
            if (client == null) return redirect;

            var json = JsonSerializer.Serialize(model);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            var response = await client.PutAsync($"api/Recitales/{id}", content);

            if (!response.IsSuccessStatusCode)
            {
                ModelState.AddModelError("", "No se pudo editar el recital (verificá tus privilegios).");
                return View(model);
            }

            return RedirectToAction("Index");
        }

        // GET: Recitales/Delete/5
        public async Task<IActionResult> Delete(int id)
        {
            var client = GetClienteAutenticado(out var redirect);
            if (client == null) return redirect;

            var response = await client.GetAsync($"api/Recitales/{id}");
            if (!response.IsSuccessStatusCode) return NotFound();

            var json = await response.Content.ReadAsStringAsync();
            var recital = JsonSerializer.Deserialize<RecitalViewModel>(json, new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            });

            return View(recital);
        }

        // POST: Recitales/Delete/5
        [HttpPost, ActionName("Delete")]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var client = GetClienteAutenticado(out var redirect);
            if (client == null) return redirect;

            await client.DeleteAsync($"api/Recitales/{id}");

            return RedirectToAction("Index");
        }
    }
}