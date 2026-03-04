using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace crs.Model.DTO
{
    public class CollegeComparisonDTO
    {
        public int CollegeId { get; set; }
        public string CollegeName { get; set; }

        public int TotalDepartments { get; set; }
        public int TotalCourses { get; set; }

        public double AvgPassPercentage { get; set; }
        public double AvgCutoffRank { get; set; }

        public double AvgFee { get; set; } // <-- new property


        public List<DepartmentComparisonDTO> Departments { get; set; }
    }
}
