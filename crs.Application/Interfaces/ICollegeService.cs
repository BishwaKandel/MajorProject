using crs.Model.DTO;
using crs.Model.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace crs.Application.Interfaces
{
    public interface ICollegeService
    {
        Task<List<College>> GetCollegesAsync();
        Task<College> GetCollegeInfoAsync(int? id);

        Task<List<CollegeComparisonDTO>> CompareCollegesAsync(List<int> collegeIds);

        Task<Course> GetCourseByIdAsync(int courseId);

        List<NearestCollegeDto> GetNearestColleges(double lat, double lng);


    }
}
