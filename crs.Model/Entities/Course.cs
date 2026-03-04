using crs.Model.CommonModels;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace crs.Model.Entities
{
    public class Course : BaseEntity
    {
        public string Name { get; set; }
        public double AverageCutoffRank { get; set; }
        public decimal Fee { get; set; }
        public int TotalSeats { get; set; }
        public double FacultyToStudentRatio { get; set; }
        public bool InternshipOpportunities { get; set; }
        public bool ScholarshipOffered { get; set; }
        public int DurationInYears { get; set; }
        public string AdmissionProcess { get; set; }
        public double Rating { get; set; }
        public double PassoutPercentage { get; set; }

        // Foreign Key to Department
        [ForeignKey("Department")]
        public int DepartmentId { get; set; }
        public Department Department { get; set; }


    }
}
