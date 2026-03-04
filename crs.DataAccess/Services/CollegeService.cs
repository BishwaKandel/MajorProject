using crs.Application.Interfaces;
using crs.DataAccess.Helper;
using crs.Model.DTO;
using crs.Model.Entities;
using Microsoft.EntityFrameworkCore;

namespace crs.DataAccess.Services
{
    public class CollegeService : ICollegeService
    {
        private readonly ApplicationDbContext _context;

        public CollegeService(ApplicationDbContext
            context)
        {
            _context = context;
        }

        public async Task<List<CollegeComparisonDTO>> CompareCollegesAsync(List<int> collegeIds)
        {
            if (collegeIds == null || !collegeIds.Any())
                return new List<CollegeComparisonDTO>();

            // Fetch colleges with departments and courses
            var colleges = await _context.College
                .Where(c => collegeIds.Contains(c.Id))
                .Include(c => c.Departments)
                    .ThenInclude(d => d.Course)
                .ToListAsync();

            // Ensure navigation properties are not null
            foreach (var college in colleges)
            {
                college.Departments ??= new List<Department>();
                foreach (var dept in college.Departments)
                {
                    dept.Course ??= new List<Course>();
                }
            }

            // Master list of all department names across selected colleges
            var masterDepartmentList = colleges
                .SelectMany(c => c.Departments)
                .Select(d => d.Name)
                .Distinct()
                .ToList();

            var result = new List<CollegeComparisonDTO>();

            foreach (var college in colleges)
            {
                var collegeDTO = new CollegeComparisonDTO
                {
                    CollegeId = college.Id,
                    CollegeName = college.Name,
                    Departments = new List<DepartmentComparisonDTO>()
                };

                int totalCourses = 0;
                double totalPassPercentage = 0;
                double totalCutoffRank = 0;
                int countPassPercentage = 0;
                int countCutoffRank = 0;
                decimal totalFee = 0;
                int feeCount = 0;

                // Compare each department in the master list
                foreach (var deptName in masterDepartmentList)
                {
                    var dept = college.Departments.FirstOrDefault(d => d.Name == deptName);

                    if (dept == null)
                    {
                        // Department not available in this college
                        collegeDTO.Departments.Add(new DepartmentComparisonDTO
                        {
                            DepartmentName = deptName,
                            IsAvailable = false,
                            AvgPassPercentage = null,
                            AvgCutoffRank = null
                        });
                    }
                    else
                    {
                        var courses = dept.Course;

                        double? avgPass = courses.Any() ? Math.Round(courses.Average(c => c.PassoutPercentage), 2) : (double?)null;
                        double? avgCutoff = courses.Any() ? Math.Round(courses.Average(c => c.AverageCutoffRank), 2) : (double?)null;


                        // Aggregate totals for the college
                        totalCourses += courses.Count;
                        if (avgPass.HasValue)
                        {
                            totalPassPercentage += avgPass.Value;
                            countPassPercentage++;
                        }
                        if (avgCutoff.HasValue)
                        {
                            totalCutoffRank += avgCutoff.Value;
                            countCutoffRank++;
                        }
                        if (courses.Any())
                        {
                            totalFee += courses.Sum(c => c.Fee);
                            feeCount += courses.Count;
                        }

                        collegeDTO.Departments.Add(new DepartmentComparisonDTO
                        {
                            DepartmentName = deptName,
                            IsAvailable = true,
                            AvgPassPercentage = avgPass,
                            AvgCutoffRank = avgCutoff
                        });
                    }
                }

                collegeDTO.TotalDepartments = college.Departments.Count;
                collegeDTO.TotalCourses = totalCourses;
                collegeDTO.AvgPassPercentage = countPassPercentage > 0 ? Math.Round(totalPassPercentage / countPassPercentage, 2) : 0;
                collegeDTO.AvgCutoffRank = countCutoffRank > 0 ? Math.Round(totalCutoffRank / countCutoffRank, 2) : 0;
                collegeDTO.AvgFee = feeCount > 0 ? Math.Round((double)(totalFee / feeCount), 0) : 0;

                result.Add(collegeDTO);
            }

            return result;
        }




        public async Task<College> GetCollegeInfoAsync(int? id)
        {
            try
            {
                if (id == null)
                {
                    return null;
                }

                var college = await _context.College
                                            .Where(c => c.Id == id).Include(c=> c.Departments)
                                             .ThenInclude(d => d.Course)
                                            .FirstOrDefaultAsync(); 

                return college;  
            }
            catch (Exception ex)
            {
                throw new Exception("An unexpected error occurred while fetching the college information.", ex);
            }

        }


        public async Task<List<College>> GetCollegesAsync()
        {
            var colleges = await _context.College.ToListAsync();
            return colleges;
        }

        public async Task<Course> GetCourseByIdAsync(int courseId)
        {
            var course = await _context.Course.FindAsync(courseId);
            if(course == null)
            {
                return null;
            }
            return course;

        }

        public List<NearestCollegeDto> GetNearestColleges(double lat, double lng)
        {
            return _context.College
                .Where(c => c.Latitude != null && c.Longitude != null)
                .AsEnumerable()
                .Select(c => new NearestCollegeDto
                {
                    Name = c.Name,
                    DistanceKm = Math.Round(
                        DistanceHelper.Haversine(
                            lat, lng,
                            c.Latitude.Value,
                            c.Longitude.Value
                        ), 2),
                    MapUrl = $"https://www.google.com/maps/dir/?api=1&destination={c.Latitude},{c.Longitude}"
                })
                .OrderBy(c => c.DistanceKm)
                .Take(6)
                .ToList();
        }
    }
}
