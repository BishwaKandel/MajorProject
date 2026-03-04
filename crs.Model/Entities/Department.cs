using crs.Model.CommonModels;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace crs.Model.Entities
{
    public class Department : BaseEntity
    {
        public string Name { get; set; }
        public string Description { get; set; }
        [ForeignKey("College")]
        public int CollegeId { get; set; } // FK to College
        public College College { get; set; }

        public ICollection<Course> Course { get; set; } = new List<Course>();

    }
}
