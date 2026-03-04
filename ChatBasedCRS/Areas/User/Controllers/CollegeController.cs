using crs.Application.Interfaces;
using crs.Model.DTO;
using crs.Model.Entities;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;

namespace ChatBasedCRS.Areas.User.Controllers
{
    [Area("User")]
    public class CollegeController : Controller
    {
        private readonly ICollegeService _collegeService;
        private readonly IEmailService _emailService;

        public CollegeController(ICollegeService collegeService, IEmailService emailService)
        {
            _collegeService = collegeService;
            _emailService = emailService;
        }
        public async Task<IActionResult> Details()
        {
            var response = await _collegeService.GetCollegesAsync();
            return View(response);
        }

        public async Task<IActionResult> CollegeInfo(int id)
        {
            var response = await _collegeService.GetCollegeInfoAsync(id);
            return View(response);
        }
        public async Task<IActionResult> CompareColleges()
        {
            var colleges = await _collegeService.GetCollegesAsync();
            return View(colleges);
        }

        [HttpPost]
        public async Task<IActionResult> CompareCollegeResult([FromBody] List<int> collegeIds)
        {
            if (collegeIds == null || collegeIds.Count < 2)
                return PartialView("_CompareCollegeResult", new List<CollegeComparisonDTO>());

            var response = await _collegeService.CompareCollegesAsync(collegeIds);

            // Pass JSON data to view
            ViewBag.ChartData = JsonConvert.SerializeObject(response);

            return PartialView("_CompareCollegeResult", response);
        }

        public async Task<IActionResult> SendQuery(CollegeQueryDTO dto)
        {
            var course = await _collegeService.GetCourseByIdAsync(dto.CourseId);
            await _emailService.SendCollegeQueryEmailAsync(dto, course.Name);
            return Ok(new { message = "Query sent successfully" });
        }
    }
}
