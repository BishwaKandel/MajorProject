using crs.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;
using NuGet.Protocol.Resources;
using System.Text.Json;

namespace ChatBasedCRS.Areas.User.Controllers
{
    [Area("User")]
    public class AdmissionController : Controller
    {
        private readonly ICollegeService _collegeService;

        public AdmissionController(ICollegeService collegeService)
        {
            _collegeService = collegeService;
        }
        public IActionResult Index()
        {
            return View();
        }

        [HttpGet]
        public IActionResult GetNearestColleges(double lat, double lng)
        {
            var colleges = _collegeService.GetNearestColleges(lat, lng);

            return Json(colleges);
        }

        public IActionResult NearestCollege()
        {
            return View();
        }

        [HttpGet]
        public async Task<IActionResult> GetUserLocation()
        {
            using var client = new HttpClient();

            var response = await client.GetStringAsync("https://freeipapi.com/api/json/");
            var json = JsonDocument.Parse(response);

            var latitude = json.RootElement.GetProperty("latitude").GetDouble();
            var longitude = json.RootElement.GetProperty("longitude").GetDouble();

            return Json(new
            {
                latitude,
                longitude
            });
        }
    }
}
