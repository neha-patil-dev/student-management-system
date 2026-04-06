using System.Net.Http;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using StudentManagement.Models;

namespace StudentManagement.Controllers
{
   

    public class StudentUIController : Controller
    {
        public async Task<IActionResult> Index()
        {
            var client = new HttpClient();
            var token = HttpContext.Session.GetString("JWToken");

            client.DefaultRequestHeaders.Authorization =
                new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);
            client.BaseAddress = new Uri($"{Request.Scheme}://{Request.Host}/");

            var response = await client.GetAsync("api/student");
            var data = await response.Content.ReadAsStringAsync();

            var students = JsonConvert.DeserializeObject<List<Student>>(data);

            return View(students);
        }
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(Student student)
        {
            var client = new HttpClient();
            client.BaseAddress = new Uri($"{Request.Scheme}://{Request.Host}/");

            var token = HttpContext.Session.GetString("JWToken");

            client.DefaultRequestHeaders.Authorization =
                new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);

            var response = await client.PostAsJsonAsync("api/student", student);

            if (response.IsSuccessStatusCode)
            {
                TempData["Message"] = "Student Added Successfully";

                return RedirectToAction("Index"); 
            }

            ViewBag.Message = "Error adding student ❌";
            return View(student);
        }
        public async Task<IActionResult> Edit(int id)
        {
            var client = new HttpClient();
            var token = HttpContext.Session.GetString("JWToken");

            client.DefaultRequestHeaders.Authorization =
                new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);
            client.BaseAddress = new Uri($"{Request.Scheme}://{Request.Host}/");

            var response = await client.GetAsync($"api/student/{id}");
            var data = await response.Content.ReadAsStringAsync();

            var student = JsonConvert.DeserializeObject<Student>(data);

            return View(student);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(Student student)
        {
            var client = new HttpClient();
            var token = HttpContext.Session.GetString("JWToken");

            client.DefaultRequestHeaders.Authorization =
                new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);
            client.BaseAddress = new Uri($"{Request.Scheme}://{Request.Host}/");

            await client.PutAsJsonAsync("api/student", student);

            return RedirectToAction("Index");
        }
        [HttpPost]
        public async Task<IActionResult> Delete(int id)
        {

            var client = new HttpClient();
            var token = HttpContext.Session.GetString("JWToken");

            client.DefaultRequestHeaders.Authorization =
                new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);
            client.BaseAddress = new Uri($"{Request.Scheme}://{Request.Host}/");

            await client.DeleteAsync($"api/student/{id}");

            TempData["Message"] = "Student Deleted Successfully ";

            return RedirectToAction("Index");
        }
    }
}
