using ApiProjectYummy.WebUI.Dtos.CategoryDtos;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System.Text;

namespace ApiProjectYummy.WebUI.Controllers
{
    public class CategoryController : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory;

        public CategoryController(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }

        public async Task<IActionResult> CategoryList()
        {
            var client = _httpClientFactory.CreateClient();
            var responseMessage = await client.GetAsync("https://localhost:7094/api/Categories");
            if (responseMessage.IsSuccessStatusCode) 
            {
               var jsonData = await responseMessage.Content.ReadAsStringAsync();
               var values = JsonConvert.DeserializeObject<List<ResultCategoryDto>>(jsonData);
                return View(values);
            }
            return View();
        }

        [HttpGet]
        public IActionResult CreateCategory() 
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> CreateCategory(CreateCategoryDto createCategoryDto) 
        {
            var client = _httpClientFactory.CreateClient();
            var jsonData = JsonConvert.SerializeObject(createCategoryDto);
            StringContent stringContent = new StringContent(jsonData, Encoding.UTF8, "application/json");
            var responseMessage = await client.PostAsync("https://localhost:7094/api/Categories", stringContent);
            if (responseMessage.IsSuccessStatusCode)
            {
                return RedirectToAction("CategoryList");
            }
            return View();
        }

        public async Task<IActionResult> ChangeCategoryStatus(int id) 
        {
             var client = _httpClientFactory.CreateClient();
            try
            {
                var getResponse = await client.GetAsync($"https://localhost:7094/api/Categories/GetCategory?id={id}");
                if (getResponse.IsSuccessStatusCode) 
                {
                    var jsonData = await getResponse.Content.ReadAsStringAsync();
                    var category = JsonConvert.DeserializeObject<UpdateCategoryDto>(jsonData);
                    if (category != null) 
                    {
                        category.Status = category.Status == "Aktif" ? "Pasif" : "Aktif";
                        var updateJsonData = JsonConvert.SerializeObject(category);
                        StringContent stringContent = new StringContent(updateJsonData, Encoding.UTF8, "application/json");
                        var updateResponse = await client.PutAsync("https://localhost:7094/api/Categories", stringContent);

                        if (updateResponse.IsSuccessStatusCode) 
                        {
                            return RedirectToAction("CategoryList");
                        }
                        else 
                        {
                           TempData["ErrorMessage"] = "Kategori durumu güncellenirken bir hata oluştu.";
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = $"Bir hata oluştu: {ex.Message}";

            }
            return RedirectToAction("CategoryList");
        }

        [HttpGet]
        public async Task<IActionResult> UpdateCategory(int id) 
        {
            var client = _httpClientFactory.CreateClient();
            var responseMessage =  await client.GetAsync("https://localhost:7094/api/Categories/GetCategory?id=" + id);
            var jsonData = await responseMessage.Content.ReadAsStringAsync();
            var value = JsonConvert.DeserializeObject<GetCategoryByIdDto>(jsonData);
            return View(value);
        }

        [HttpPost]
        public async Task<IActionResult> UpdateCategory(UpdateCategoryDto updateCategoryDto) 
        {
            var client = _httpClientFactory.CreateClient();
            var jsonData = JsonConvert.SerializeObject(updateCategoryDto);
            StringContent stringContent = new StringContent(jsonData, Encoding.UTF8, "application/json");
            await client.PutAsync("https://localhost:7094/api/Categories", stringContent);
            return RedirectToAction("CategoryList");
           
        }
    }
}
