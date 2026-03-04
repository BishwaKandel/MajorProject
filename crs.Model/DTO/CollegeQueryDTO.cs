using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace crs.Model.DTO
{
    public class CollegeQueryDTO
    {
        public string Name { get; set; } = null!;
        public string Email { get; set; } = null!;
        public string? Phone { get; set; }
        public int CourseId { get; set; }
        public string? Message { get; set; }
    }
}
