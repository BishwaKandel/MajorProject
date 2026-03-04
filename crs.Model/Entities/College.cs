using crs.Model.Common;
using crs.Model.CommonModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace crs.Model.Entities
{
    public class College : BaseEntity
    {
        public string Name { get; set; }
        public string Location { get; set; }
        public CollegeType Type { get; set; } 
        public string ContactNumber { get; set; }
        public string Email { get; set; }
        public bool HostelAvailability { get; set; }
        public string Description { get; set; }
        public float? Latitude { get; set; }
        public float? Longitude { get; set; }
        public string? LogoFile { get; set; } = null;

        // Navigation: One College has many Departments
        public ICollection<Department> Departments { get; set; } = new List<Department>();
    }
}
