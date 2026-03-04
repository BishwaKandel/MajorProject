using crs.Model.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace crs.Model.DTO
{
    public class DepartmentComparisonDTO
    {
        public string DepartmentName { get; set; }
        public double? AvgPassPercentage { get; set; }
        public double? AvgCutoffRank { get; set; }
        public bool IsAvailable { get; set; }
        public List<Course> Courses { get; set; } = new List<Course>(); // <-- needed for fee calculation

    }
}
