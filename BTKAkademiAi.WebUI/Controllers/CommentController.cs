using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using BTKAkademiAi.WebUI.Dtos.CommentDtos;
using System.Text;

namespace BTKAkademiAi.WebUI.Controllers
{
    public class CommentController : Controller
    {
       private readonly IHttpClientFactory _httpClientFactory;

        public CommentController(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }
        
        public async Task<IActionResult> CommentList()
        {
            var client = _httpClientFactory.CreateClient();
            var response = await client.GetAsync("http://localhost:5035/api/Comment");
            if (response.IsSuccessStatusCode)
            {
                var content = await response.Content.ReadAsStringAsync();
                var comments = JsonConvert.DeserializeObject<List<ResultCommentDto>>(content);
                return View(comments);
            }
            else
            {
                // Handle error response
                return View(new List<ResultCommentDto>());
            }
        }

        public async Task<IActionResult> ArticleCommentList()
        {
            var client = _httpClientFactory.CreateClient();
            var response = await client.GetAsync("http://localhost:5035/api/Comment/CommentWithArticleAndAuthor");
            if (response.IsSuccessStatusCode)
            {
                var content = await response.Content.ReadAsStringAsync();
                var comments = JsonConvert.DeserializeObject<List<ResultCommentDto>>(content);
                return View(comments);
            }
            else
            {
                // Handle error response
                return View(new List<ResultCommentDto>());
            }
        }

        
       [HttpPost]
        public async Task<IActionResult> CreateComment(CreateCommentDto dto)
        {
            dto.CreatedAt = DateTime.Now;
            dto.IsConfirmed = true;          // test için true, sonra false yaparsın
            dto.CommentStatus = "Approved";  // test için

            var client = _httpClientFactory.CreateClient();
            var json = JsonConvert.SerializeObject(dto);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            var response = await client.PostAsync("http://localhost:5035/api/Comment", content);

            if (!response.IsSuccessStatusCode)
            {
                var error = await response.Content.ReadAsStringAsync();
                return Content($"Status: {(int)response.StatusCode}\n{error}");
            }

            return RedirectToAction("BlogListByCategories", "Blog", new { id = dto.ArticleId });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ChangeStatus(int id, string status)
        {
            var client = _httpClientFactory.CreateClient();
            var json = JsonConvert.SerializeObject(new { id, status });
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            var response = await client.PutAsync("http://localhost:5035/api/Comment/ChangeStatus", content);
            if (!response.IsSuccessStatusCode)
                TempData["Error"] = "Durum güncellenemedi.";

            return RedirectToAction("CommentList");   // bu view'u hangi aksiyon gösteriyorsa onu yaz
        }

        [HttpPost]
        public async Task<IActionResult> PostVisitorComment(AddVisitorCommentDto dto)
        {
            var client = _httpClientFactory.CreateClient();
            var content = new StringContent(JsonConvert.SerializeObject(dto), Encoding.UTF8, "application/json");

            var response = await client.PostAsync("http://localhost:5035/api/Comment/AddVisitorComment", content);

            if (!response.IsSuccessStatusCode)
                return Content($"Status: {(int)response.StatusCode}\n{await response.Content.ReadAsStringAsync()}");

            return RedirectToAction("BlogListByCategories", "Blog", new { id = dto.ArticleId });
        }

    }
}