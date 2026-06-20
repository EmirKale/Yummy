using ApiProjectYummy.WebUI.Dtos.ReservationDtos;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System.Text;

namespace ApiProjectYummy.WebUI.Controllers
{
    public class ReservationController : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory;

        public ReservationController(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }

        public async Task<IActionResult> ReservationList()
        {
            var client = _httpClientFactory.CreateClient();
            var responseMessage = await client.GetAsync("https://localhost:7094/api/Reservations");
            if (responseMessage.IsSuccessStatusCode)
            {
                var jsonData = await responseMessage.Content.ReadAsStringAsync();
                var values = JsonConvert.DeserializeObject<List<ResultReservationDto>>(jsonData);
                return View(values);
            }
            return View();
        }

        [HttpGet]
        public IActionResult CreateReservation()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> CreateReservation(CreateReservationDto createReservationDto)
        {
            var client = _httpClientFactory.CreateClient();
            var jsonData = JsonConvert.SerializeObject(createReservationDto);
            StringContent stringContent = new StringContent(jsonData, Encoding.UTF8, "application/json");
            var responseMessage = await client.PostAsync("https://localhost:7094/api/Reservations", stringContent);
            if (responseMessage.IsSuccessStatusCode)
            {
                return RedirectToAction("ReservationList");
            }
            return View();
        }

        public async Task<IActionResult> DeleteReservation(int id)
        {
            var client = _httpClientFactory.CreateClient();
            await client.DeleteAsync("https://localhost:7094/api/Reservations?id=" + id);
            return RedirectToAction("ReservationList");
        }

        [HttpGet]
        public async Task<IActionResult> UpdateReservation(int id)
        {
            var client = _httpClientFactory.CreateClient();
            var responseMessage = await client.GetAsync("https://localhost:7094/api/Reservations/GetReservation?id=" + id);
            var jsonData = await responseMessage.Content.ReadAsStringAsync();
            var value = JsonConvert.DeserializeObject<GetReservationByIdDto>(jsonData);
            return View(value);
        }

        [HttpPost]
        public async Task<IActionResult> UpdateReservation(UpdateReservationDto updateReservationDto)
        {
            var client = _httpClientFactory.CreateClient();
            var jsonData = JsonConvert.SerializeObject(updateReservationDto);
            StringContent stringContent = new StringContent(jsonData, Encoding.UTF8, "application/json");
            await client.PutAsync("https://localhost:7094/api/Reservations", stringContent);
            return RedirectToAction("ReservationList");

        }
        public async Task<IActionResult> AcceptReservation(int id)
        {
            var client = _httpClientFactory.CreateClient();
            var responseMessage = await client.GetAsync("https://localhost:7094/api/Reservations/GetReservation?id=" + id);
            var jsonData = await responseMessage.Content.ReadAsStringAsync();
            var value = JsonConvert.DeserializeObject<GetReservationByIdDto>(jsonData);
            value.Status = "Onaylandı";

            UpdateReservationDto updateReservationDto = new UpdateReservationDto
            {
                ReservationId = value.ReservationId,
                NameSurname = value.NameSurname,
                Email = value.Email,
                PhoneNumber = value.PhoneNumber,
                CountofPeople = value.CountofPeople,
                ReservationDate = value.ReservationDate,
                ReservationTime = value.ReservationTime,
                Message = value.Message,
                Status = "Onaylandı"
            };
            var updatedJsonData = JsonConvert.SerializeObject(updateReservationDto);
            StringContent stringContent = new StringContent(updatedJsonData, Encoding.UTF8, "application/json");
            await client.PutAsync("https://localhost:7094/api/Reservations", stringContent);
            return RedirectToAction("ReservationList");
        }
        public async Task<IActionResult> WaitReservation(int id)
        {
            var client = _httpClientFactory.CreateClient();
            var responseMessage = await client.GetAsync("https://localhost:7094/api/Reservations/GetReservation?id=" + id);
            var jsonData = await responseMessage.Content.ReadAsStringAsync();
            var value = JsonConvert.DeserializeObject<GetReservationByIdDto>(jsonData);
            value.Status = "Onay Bekliyor";

            UpdateReservationDto updateReservationDto = new UpdateReservationDto
            {
                ReservationId = value.ReservationId,
                NameSurname = value.NameSurname,
                Email = value.Email,
                PhoneNumber = value.PhoneNumber,
                CountofPeople = value.CountofPeople,
                ReservationDate = value.ReservationDate,
                ReservationTime = value.ReservationTime,
                Message = value.Message,
                Status = "Onay Bekliyor"
            };
            var updatedJsonData = JsonConvert.SerializeObject(updateReservationDto);
            StringContent stringContent = new StringContent(updatedJsonData, Encoding.UTF8, "application/json");
            await client.PutAsync("https://localhost:7094/api/Reservations", stringContent);
            return RedirectToAction("ReservationList");
        }
        public async Task<IActionResult> CancelReservation(int id)
        {
            var client = _httpClientFactory.CreateClient();
            var responseMessage = await client.GetAsync("https://localhost:7094/api/Reservations/GetReservation?id=" + id);
            var jsonData = await responseMessage.Content.ReadAsStringAsync();
            var value = JsonConvert.DeserializeObject<GetReservationByIdDto>(jsonData);
            value.Status = "İptal Edildi";

            UpdateReservationDto updateReservationDto = new UpdateReservationDto
            {
                ReservationId = value.ReservationId,
                NameSurname = value.NameSurname,
                Email = value.Email,
                PhoneNumber = value.PhoneNumber,
                CountofPeople = value.CountofPeople,
                ReservationDate = value.ReservationDate,
                ReservationTime = value.ReservationTime,
                Message = value.Message,
                Status = "İptal Edildi"
            };
            var updatedJsonData = JsonConvert.SerializeObject(updateReservationDto);
            StringContent stringContent = new StringContent(updatedJsonData, Encoding.UTF8, "application/json");
            await client.PutAsync("https://localhost:7094/api/Reservations", stringContent);
            return RedirectToAction("ReservationList");
        }
    }
}
