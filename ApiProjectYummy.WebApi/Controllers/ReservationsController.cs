using ApiProjectYummy.WebApi.Context;
using ApiProjectYummy.WebApi.Dtos.ReservationDtos;
using ApiProjectYummy.WebApi.Entities;
using AutoMapper;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ApiProjectYummy.WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ReservationsController : ControllerBase
    {
        private readonly ApiContext _context;
        private readonly IMapper _mapper;

        public ReservationsController(ApiContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        [HttpGet]
        public IActionResult ReservationList()
        {
            var values = _context.Reservations.ToList();
            return Ok(values);
        }

        [HttpPost]
        public IActionResult CreateReservation(CreateReservationDto createReservationDto)
        {
            var value = _mapper.Map<Reservation>(createReservationDto);
            _context.Reservations.Add(value);
            _context.SaveChanges();
            return Ok("Rezervasyon Ekleme İşlemi Başarılı");
        }

        [HttpDelete]
        public IActionResult DeleteReservation(int id)
        {
            var value = _context.Reservations.Find(id);
            _context.Reservations.Remove(value);
            _context.SaveChanges();
            return Ok("Rezervasyon Silme İşlemi Başarılı");
        }

        [HttpGet("GetReservation")]
        public IActionResult GetReservation(int id)
        {
            var value = _context.Reservations.Find(id);
            return Ok(value);
        }

        [HttpPut]
        public IActionResult UpdateReservation(UpdateReservationDto updateReservationDto)
        {
            var value = _mapper.Map<Reservation>(updateReservationDto);
            _context.Reservations.Update(value);
            _context.SaveChanges();
            return Ok("Rezervasyon Güncelleme İşlemi Başarılı");
        }
        [HttpGet("GetTotalReservationCount")]
        public IActionResult GetTotalReservationCount() 
        {
            var value = _context.Reservations.Count();
            return Ok(value);
        }
        [HttpGet("GetTotalCustomerCount")]
        public IActionResult GetTotalCustomerCount()
        {
            var value = _context.Reservations.Sum(x => x.CountofPeople);
            return Ok(value);
        }
        [HttpGet("GetPendingReservation")]
        public IActionResult GetPendingReservation()
        {
            var value = _context.Reservations.Where(x => x.Status == "Onay Bekliyor").Count();
            return Ok(value);
        }
        [HttpGet("GetApprovedReservation")]
        public IActionResult GetApprovedReservation()
        {
            var value = _context.Reservations.Where(x => x.Status == "Onaylandı").Count();
            return Ok(value);
        }
        [HttpGet("GetReservationStats")]
        public IActionResult GetReservationStats() 
        {
            DateTime today = DateTime.Today;
            DateTime fourMonthAgo = today.AddMonths(-3);

            var rawData = _context.Reservations
                .Where(r => r.ReservationDate >= fourMonthAgo)
                .GroupBy(r => new {r.ReservationDate.Year, r.ReservationDate.Month })
                .Select(g => new
                {
                    g.Key.Year,
                    g.Key.Month,
                    Approved = g.Count(x => x.Status == "Onaylandı"),
                    Pending = g.Count(x => x.Status == "Onay Bekliyor"),
                    Canceled = g.Count(x => x.Status == "İptal Edildi")
                }).OrderBy(x => x.Year).ThenBy(x => x.Month)
                .ToList();

            var result = rawData.Select(x => new ReservationChartDto 
            {
                Month = new DateTime(x.Year, x.Month,1).ToString("MMM yyy"),
                Approved = x.Approved,
                Pending = x.Pending,
                Canceled = x.Canceled
            }).ToList();
            return Ok(result);
        }
    }
}
